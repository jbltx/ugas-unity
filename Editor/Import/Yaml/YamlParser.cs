using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Jbltx.Ugas.Editor.Yaml
{
    /// <summary>Thrown when YAML input uses a construct outside the supported subset.</summary>
    public sealed class YamlParseException : Exception
    {
        public YamlParseException(string message) : base(message) { }
    }

    /// <summary>
    /// A small, dependency-free parser for the regular YAML subset used by the UGAS genre-pack
    /// entity files. It supports:
    /// <list type="bullet">
    /// <item>block mappings (<c>key: value</c>) with 2-space-style indentation,</item>
    /// <item>block sequences (<c>- item</c>), including <c>- key: value</c> maps inside sequences,</item>
    /// <item>scalar values (bare or single/double quoted), <c>#</c> comments, and blank lines,</item>
    /// <item>flow mappings (<c>{a: 1, b: 2}</c>) and flow sequences (<c>[a, b]</c>), nested, and
    /// spanning several lines,</item>
    /// <item>several documents separated by <c>---</c> (see <see cref="ParseAll"/>).</item>
    /// </list>
    /// It rejects anchors, aliases, tags, and block scalars (<c>|</c>/<c>&gt;</c>) with a
    /// <see cref="YamlParseException"/> so unsupported input fails loudly rather than silently
    /// mis-parsing. For the authoritative JSON schema variants, use Newtonsoft directly instead.
    /// </summary>
    public static class YamlParser
    {
        private sealed class Line
        {
            public int Indent;
            public string Content;
            public int Number;
        }

        /// <summary>
        /// Parse a single YAML document into a <see cref="YamlNode"/> tree. A stream holding several
        /// documents (separated by <c>---</c>) is an error here; use <see cref="ParseAll"/> for it.
        /// </summary>
        public static YamlNode Parse(string text)
        {
            var documents = ParseAll(text);
            if (documents.Count > 1)
                throw new YamlParseException($"Expected one YAML document, found {documents.Count}; use ParseAll.");
            return documents.Count == 0 ? new YamlMapping() : documents[0];
        }

        /// <summary>
        /// Parse every document of a YAML stream, in order. Documents are separated by a <c>---</c>
        /// line (a UGAS pack entity file may hold several entities this way); empty documents, such as
        /// one before a leading <c>---</c>, are skipped.
        /// </summary>
        public static List<YamlNode> ParseAll(string text)
        {
            if (text == null) throw new ArgumentNullException(nameof(text));

            var result = new List<YamlNode>();
            foreach (var lines in Preprocess(text))
            {
                if (lines.Count == 0) continue;
                int index = 0;
                result.Add(ParseBlock(lines, ref index, lines[0].Indent));
                if (index < lines.Count)
                    throw new YamlParseException(
                        $"Unexpected content at line {lines[index].Number}: '{lines[index].Content}'. Separate documents with '---'.");
            }
            return result;
        }

        // Splits the stream into documents at `---` / `...` markers and drops blank and comment lines.
        private static List<List<Line>> Preprocess(string text)
        {
            var documents = new List<List<Line>>();
            var result = new List<Line>();
            documents.Add(result);
            var rawLines = text.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
            for (int i = 0; i < rawLines.Length; i++)
            {
                string raw = rawLines[i];
                if (raw.IndexOf('\t') >= 0)
                {
                    throw new YamlParseException($"Tab indentation is not supported (line {i + 1}).");
                }

                int indent = 0;
                while (indent < raw.Length && raw[indent] == ' ') indent++;

                string content = raw.Substring(indent);

                // Skip blank lines and full-line comments; a document marker starts the next document.
                if (content.Length == 0) continue;
                if (content[0] == '#') continue;
                if (IsDocumentMarker(raw))
                {
                    result = new List<Line>();
                    documents.Add(result);
                    continue;
                }

                var state = new ScanState();
                int cut = Scan(content, 0, ref state, false, 0);
                if (cut >= 0) content = content.Substring(0, cut);
                content = content.TrimEnd();
                if (content.Length == 0) continue;

                // A flow collection left open on this line continues on the following ones. Quote
                // state carries across lines, so a quoted scalar may span them.
                int startLine = i + 1;
                bool commentCut = cut >= 0;
                int flowStart = FlowStart(content);
                if (flowStart >= 0)
                {
                    state = new ScanState();
                    Scan(content, flowStart, ref state, true, flowStart);
                    // Set when a plain scalar in progress is followed by a blank line or a comment:
                    // YAML folds the former into a newline and the latter ends the scalar, which
                    // this subset does not model, so such a scalar may not continue.
                    bool broken = commentCut && PlainInProgress(content);
                    while (state.Depth > 0 || state.InSingle || state.InDouble)
                    {
                        bool inQuote = state.InSingle || state.InDouble;
                        // YAML folds multi-line quoted scalars with rules this subset does not
                        // implement (escaped line breaks, blank lines as newlines): reject them.
                        if (state.InDouble && EndsWithEscape(content))
                            throw new YamlParseException($"Escaped line break in a quoted scalar is not supported (line {i + 1}).");
                        if (++i >= rawLines.Length || IsDocumentMarker(rawLines[i]))
                            throw new YamlParseException($"Unterminated flow collection starting at line {startLine}.");
                        if (rawLines[i].IndexOf('\t') >= 0)
                            throw new YamlParseException($"Tab indentation is not supported (line {i + 1}).");
                        string next = rawLines[i].Trim();
                        if (inQuote && next.Length == 0)
                            throw new YamlParseException($"Blank line in a quoted scalar is not supported (line {i + 1}).");
                        if (!inQuote && (next.Length == 0 || next.StartsWith("#")))
                        {
                            if (PlainInProgress(content)) broken = true;
                            continue;
                        }
                        if (broken && next[0] != ',' && next[0] != ']' && next[0] != '}')
                            throw new YamlParseException(
                                $"A plain scalar continued after a blank or comment line is not supported (line {i + 1}).");
                        broken = false;
                        // Scan the continuation joined to what came before, so a plain scalar in
                        // progress (an apostrophe in "The\n  '80s") is not mistaken for a quote.
                        string joined = content + " " + next;
                        int nextCut = Scan(joined, content.Length + 1, ref state, true, flowStart);
                        if (nextCut >= 0) joined = joined.Substring(0, nextCut);
                        content = joined.TrimEnd();
                        if (nextCut >= 0 && !state.InSingle && !state.InDouble && PlainInProgress(content)) broken = true;
                    }
                }

                result.Add(new Line { Indent = indent, Content = content, Number = startLine });
            }
            return documents;
        }

        // True when the text ends inside a plain scalar, so a following line would continue it.
        private static bool PlainInProgress(string content)
        {
            if (content.Length == 0) return false;
            char last = content[content.Length - 1];
            return "[{,:]}\"'".IndexOf(last) < 0;
        }

        private static bool EndsWithEscape(string s)
        {
            int n = 0;
            for (int p = s.Length - 1; p >= 0 && s[p] == '\\'; p--) n++;
            return n % 2 == 1;
        }

        private static bool IsDocumentMarker(string raw) =>
            raw == "---" || raw.StartsWith("--- ") || raw.TrimEnd() == "---" || raw.TrimEnd() == "...";

        private struct ScanState
        {
            public bool InSingle, InDouble;
            public int Depth;
        }

        // Scans s from the given index, carrying quote state (and, when countBrackets, the net count
        // of open flow brackets) in state. A quote opens a quoted scalar only at a token boundary, so
        // an apostrophe inside a plain scalar ("Hero's") is text. Returns the index of an unquoted
        // "# comment", or -1.
        private static int Scan(string s, int from, ref ScanState state, bool countBrackets, int boundaryFrom)
        {
            for (int i = from; i < s.Length; i++)
            {
                char c = s[i];
                if (state.InDouble)
                {
                    if (c == '\\') i++; // an escaped character never closes the quote
                    else if (c == '"') state.InDouble = false;
                }
                else if (state.InSingle)
                {
                    if (c == '\'')
                    {
                        if (i + 1 < s.Length && s[i + 1] == '\'') i++; // '' is an escaped quote
                        else state.InSingle = false;
                    }
                }
                else if ((c == '"' || c == '\'') && IsTokenBoundary(s, boundaryFrom, i))
                {
                    if (c == '"') state.InDouble = true;
                    else state.InSingle = true;
                }
                else if (c == '#' && (i == 0 || s[i - 1] == ' ')) return i;
                else if (countBrackets && (c == '{' || c == '[')) state.Depth++;
                else if (countBrackets && (c == '}' || c == ']')) state.Depth--;
            }
            return -1;
        }

        // True when a scalar may start at index i: at the start, or after '{', '[', ',', ':', or a
        // "- " / "? " indicator.
        private static bool IsTokenBoundary(string s, int from, int i)
        {
            int p = i - 1;
            while (p >= from && s[p] == ' ') p--;
            if (p < from) return true;
            char c = s[p];
            if (c == '{' || c == '[' || c == ',' || c == ':') return true;
            return (c == '-' || c == '?') && (p == from || s[p - 1] == ' ');
        }

        // Index where a flow collection starts in a line's value ("{..." / "- [..." / "key: {..."), or -1.
        private static int FlowStart(string content)
        {
            string s = content;
            int offset = 0;
            while (s.StartsWith("- "))
            {
                int skip = 2;
                while (skip < s.Length && s[skip] == ' ') skip++;
                offset += skip;
                s = s.Substring(skip);
            }
            if (IsFlowStart(s)) return offset;
            int colon = FindKeyColon(s);
            if (colon < 0) return -1;
            int v = colon + 1;
            while (v < s.Length && s[v] == ' ') v++;
            return v < s.Length && IsFlowStart(s.Substring(v)) ? offset + v : -1;
        }

        private static bool IsFlowStart(string s) => s.Length > 0 && (s[0] == '{' || s[0] == '[');

        // Parses a block (mapping or sequence) whose entries share the given indent.
        private static YamlNode ParseBlock(List<Line> lines, ref int index, int indent)
        {
            if (index >= lines.Count) return new YamlMapping();

            if (IsFlowStart(lines[index].Content))
            {
                var line = lines[index++];
                return ParseValue(line.Content, line.Number);
            }

            bool isSequence = lines[index].Content.StartsWith("- ") || lines[index].Content == "-";
            return isSequence
                ? (YamlNode)ParseSequence(lines, ref index, indent)
                : ParseMapping(lines, ref index, indent);
        }

        private static YamlMapping ParseMapping(List<Line> lines, ref int index, int indent)
        {
            var map = new YamlMapping();
            while (index < lines.Count)
            {
                var line = lines[index];
                if (line.Indent < indent) break;
                if (line.Indent > indent)
                {
                    throw new YamlParseException(
                        $"Unexpected indentation at line {line.Number}: expected {indent}, found {line.Indent}.");
                }

                int colon = IsFlowStart(line.Content) ? -1 : FindKeyColon(line.Content);
                if (colon < 0)
                {
                    throw new YamlParseException(
                        $"Expected 'key: value' mapping entry at line {line.Number}: '{line.Content}'.");
                }

                string key = Unquote(line.Content.Substring(0, colon).Trim());
                string rest = line.Content.Substring(colon + 1).Trim();
                index++;

                if (rest.Length > 0)
                {
                    map.Add(key, ParseValue(rest, line.Number));
                }
                else
                {
                    // Nested block: must be more-indented, or an equally-indented sequence
                    // (YAML allows a sequence under a key at the same indent as the key).
                    if (index < lines.Count && lines[index].Indent > indent)
                    {
                        int childIndent = lines[index].Indent;
                        map.Add(key, ParseBlock(lines, ref index, childIndent));
                    }
                    else if (index < lines.Count && lines[index].Indent == indent &&
                             (lines[index].Content.StartsWith("- ") || lines[index].Content == "-"))
                    {
                        map.Add(key, ParseSequence(lines, ref index, indent));
                    }
                    else
                    {
                        // Key with no value -> null mapping.
                        map.Add(key, new YamlScalar(string.Empty, false));
                    }
                }
            }
            return map;
        }

        private static YamlSequence ParseSequence(List<Line> lines, ref int index, int indent)
        {
            var seq = new YamlSequence();
            while (index < lines.Count)
            {
                var line = lines[index];
                if (line.Indent < indent) break;
                if (line.Indent > indent)
                {
                    throw new YamlParseException(
                        $"Unexpected indentation at line {line.Number} inside sequence.");
                }
                if (!(line.Content.StartsWith("- ") || line.Content == "-")) break;

                string itemContent = line.Content == "-" ? string.Empty : line.Content.Substring(2).Trim();

                if (itemContent.Length == 0)
                {
                    // Block item on following lines.
                    index++;
                    if (index < lines.Count && lines[index].Indent > indent)
                    {
                        seq.Items.Add(ParseBlock(lines, ref index, lines[index].Indent));
                    }
                    else
                    {
                        seq.Items.Add(new YamlScalar(string.Empty, false));
                    }
                    continue;
                }

                int colon = IsFlowStart(itemContent) ? -1 : FindKeyColon(itemContent);
                if (colon >= 0)
                {
                    // Inline-started mapping: "- key: value" (possibly with more keys indented below).
                    int virtualIndent = indent + 2;
                    var map = new YamlMapping();

                    string key = Unquote(itemContent.Substring(0, colon).Trim());
                    string rest = itemContent.Substring(colon + 1).Trim();
                    index++;

                    if (rest.Length > 0)
                    {
                        map.Add(key, ParseValue(rest, line.Number));
                    }
                    else if (index < lines.Count && lines[index].Indent > virtualIndent)
                    {
                        map.Add(key, ParseBlock(lines, ref index, lines[index].Indent));
                    }
                    else if (index < lines.Count && lines[index].Indent == virtualIndent &&
                             (lines[index].Content.StartsWith("- ") || lines[index].Content == "-"))
                    {
                        map.Add(key, ParseSequence(lines, ref index, virtualIndent));
                    }
                    else
                    {
                        map.Add(key, new YamlScalar(string.Empty, false));
                    }

                    // Continuation keys of the same inline map are indented to virtualIndent.
                    ParseMappingInto(map, lines, ref index, virtualIndent);
                    seq.Items.Add(map);
                }
                else
                {
                    // Scalar sequence item.
                    seq.Items.Add(ParseValue(itemContent, line.Number));
                    index++;
                }
            }
            return seq;
        }

        // Appends additional same-indent mapping entries into an existing map.
        private static void ParseMappingInto(YamlMapping map, List<Line> lines, ref int index, int indent)
        {
            while (index < lines.Count)
            {
                var line = lines[index];
                if (line.Indent != indent) break;
                if (line.Content.StartsWith("- ") || line.Content == "-") break;

                int colon = FindKeyColon(line.Content);
                if (colon < 0) break;

                string key = Unquote(line.Content.Substring(0, colon).Trim());
                string rest = line.Content.Substring(colon + 1).Trim();
                index++;

                if (rest.Length > 0)
                {
                    map.Add(key, ParseValue(rest, line.Number));
                }
                else if (index < lines.Count && lines[index].Indent > indent)
                {
                    map.Add(key, ParseBlock(lines, ref index, lines[index].Indent));
                }
                else if (index < lines.Count && lines[index].Indent == indent &&
                         (lines[index].Content.StartsWith("- ") || lines[index].Content == "-"))
                {
                    map.Add(key, ParseSequence(lines, ref index, indent));
                }
                else
                {
                    map.Add(key, new YamlScalar(string.Empty, false));
                }
            }
        }

        // Parses an inline value: a flow collection, or a scalar. Constructs outside the subset throw.
        private static YamlNode ParseValue(string text, int lineNumber)
        {
            text = text.Trim();
            if (IsFlowStart(text))
            {
                int pos = 0;
                var node = ParseFlowNode(text, ref pos, lineNumber);
                SkipSpaces(text, ref pos);
                if (pos < text.Length)
                    throw new YamlParseException(
                        $"Unexpected '{text.Substring(pos)}' after flow collection at line {lineNumber}.");
                return node;
            }
            RejectUnsupported(text, lineNumber);
            return new YamlScalar(StripQuotes(text, out bool q), q);
        }

        private static void RejectUnsupported(string text, int lineNumber)
        {
            if (text.Length == 0) return;
            switch (text[0])
            {
                case '&': throw new YamlParseException($"Anchors are not supported (line {lineNumber}): '{text}'.");
                case '*': throw new YamlParseException($"Aliases are not supported (line {lineNumber}): '{text}'.");
                case '!': throw new YamlParseException($"Tags are not supported (line {lineNumber}): '{text}'.");
                case '|':
                case '>': throw new YamlParseException($"Block scalars are not supported (line {lineNumber}): '{text}'.");
                case '}':
                case ']': throw new YamlParseException($"Unbalanced '{text[0]}' at line {lineNumber}.");
            }
        }

        private static void SkipSpaces(string s, ref int pos)
        {
            while (pos < s.Length && s[pos] == ' ') pos++;
        }

        private static YamlNode ParseFlowNode(string s, ref int pos, int lineNumber)
        {
            SkipSpaces(s, ref pos);
            if (pos >= s.Length)
                throw new YamlParseException($"Unterminated flow collection at line {lineNumber}.");
            if (s[pos] == '{') return ParseFlowMapping(s, ref pos, lineNumber);
            if (s[pos] == '[') return ParseFlowSequence(s, ref pos, lineNumber);
            return ParseFlowScalar(s, ref pos, lineNumber, isKey: false);
        }

        private static YamlMapping ParseFlowMapping(string s, ref int pos, int lineNumber)
        {
            var map = new YamlMapping();
            pos++; // '{'
            while (true)
            {
                SkipSpaces(s, ref pos);
                if (pos >= s.Length) throw new YamlParseException($"Unterminated flow mapping at line {lineNumber}.");
                if (s[pos] == '}') { pos++; return map; }

                var key = ParseFlowScalar(s, ref pos, lineNumber, isKey: true);
                if (key.Raw.Length == 0 && !key.WasQuoted)
                    throw new YamlParseException($"Empty key in flow mapping at line {lineNumber}.");
                SkipSpaces(s, ref pos);
                YamlNode value;
                if (pos < s.Length && s[pos] == ':')
                {
                    pos++;
                    SkipSpaces(s, ref pos);
                    value = pos < s.Length && (s[pos] == ',' || s[pos] == '}')
                        ? new YamlScalar(string.Empty, false)
                        : ParseFlowNode(s, ref pos, lineNumber);
                }
                else
                {
                    value = new YamlScalar(string.Empty, false); // "{a, b}": keys with null values
                }
                map.Add(key.Raw, value);

                SkipSpaces(s, ref pos);
                if (pos >= s.Length) throw new YamlParseException($"Unterminated flow mapping at line {lineNumber}.");
                if (s[pos] == ',') { pos++; continue; }
                if (s[pos] == '}') { pos++; return map; }
                throw new YamlParseException(
                    $"Expected ',' or '}}' in flow mapping at line {lineNumber}, found '{s.Substring(pos)}'.");
            }
        }

        private static YamlSequence ParseFlowSequence(string s, ref int pos, int lineNumber)
        {
            var seq = new YamlSequence();
            pos++; // '['
            while (true)
            {
                SkipSpaces(s, ref pos);
                if (pos >= s.Length) throw new YamlParseException($"Unterminated flow sequence at line {lineNumber}.");
                if (s[pos] == ']') { pos++; return seq; }
                if (s[pos] == ',') throw new YamlParseException($"Empty entry in flow sequence at line {lineNumber}.");

                seq.Items.Add(ParseFlowNode(s, ref pos, lineNumber));

                SkipSpaces(s, ref pos);
                if (pos >= s.Length) throw new YamlParseException($"Unterminated flow sequence at line {lineNumber}.");
                if (s[pos] == ',') { pos++; continue; }
                if (s[pos] == ']') { pos++; return seq; }
                if (s[pos] == ':')
                    throw new YamlParseException(
                        $"Single-pair mappings inside flow sequences are not supported (line {lineNumber}); use {{key: value}}.");
                throw new YamlParseException(
                    $"Expected ',' or ']' in flow sequence at line {lineNumber}, found '{s.Substring(pos)}'.");
            }
        }

        // A quoted or plain scalar inside a flow collection. Plain scalars end at ',', ']', '}', and
        // (for keys, or any ': ') at a ':' followed by a space or a flow indicator.
        private static YamlScalar ParseFlowScalar(string s, ref int pos, int lineNumber, bool isKey)
        {
            char c = s[pos];
            if (c == '"' || c == '\'')
            {
                int start = pos++;
                var sb = new StringBuilder();
                while (true)
                {
                    if (pos >= s.Length)
                        throw new YamlParseException($"Unterminated quoted scalar at line {lineNumber}.");
                    char d = s[pos];
                    if (c == '"' && d == '\\' && pos + 1 < s.Length)
                    {
                        sb.Append(d).Append(s[pos + 1]);
                        pos += 2;
                        continue;
                    }
                    if (d == c)
                    {
                        if (c == '\'' && pos + 1 < s.Length && s[pos + 1] == '\'')
                        {
                            sb.Append('\'');
                            pos += 2;
                            continue;
                        }
                        pos++;
                        break;
                    }
                    sb.Append(d);
                    pos++;
                }
                return new YamlScalar(c == '"' ? UnescapeDouble(sb.ToString()) : sb.ToString(), true);
            }

            if (c == '{' || c == '[')
                throw new YamlParseException($"Flow collections as mapping keys are not supported (line {lineNumber}).");

            int begin = pos;
            while (pos < s.Length)
            {
                char d = s[pos];
                if (d == ',' || d == ']' || d == '}') break;
                if (d == ':' && (pos + 1 >= s.Length || s[pos + 1] == ' ' || s[pos + 1] == ',' ||
                                 s[pos + 1] == ']' || s[pos + 1] == '}'))
                    break;
                if (d == '{' || d == '[')
                    throw new YamlParseException($"Unexpected '{d}' inside a flow scalar at line {lineNumber}.");
                pos++;
            }
            string raw = s.Substring(begin, pos - begin).Trim();
            RejectUnsupported(raw, lineNumber);
            return new YamlScalar(raw, false);
        }

        // Finds the colon that separates a mapping key from its value, ignoring colons inside
        // quotes and requiring the colon to be followed by EOL or whitespace.
        private static int FindKeyColon(string s)
        {
            bool inSingle = false, inDouble = false;
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                if (c == '\'' && !inDouble) inSingle = !inSingle;
                else if (c == '"' && !inSingle) inDouble = !inDouble;
                else if (c == ':' && !inSingle && !inDouble)
                {
                    if (i + 1 >= s.Length || s[i + 1] == ' ') return i;
                }
            }
            return -1;
        }

        private static string Unquote(string s) => StripQuotes(s, out _);

        // Removes surrounding single/double quotes if present, reporting whether the value was quoted.
        private static string StripQuotes(string s, out bool wasQuoted)
        {
            wasQuoted = false;
            if (s.Length >= 2)
            {
                char first = s[0], last = s[s.Length - 1];
                if (first == '"' && last == '"')
                {
                    wasQuoted = true;
                    return UnescapeDouble(s.Substring(1, s.Length - 2));
                }
                if (first == '\'' && last == '\'')
                {
                    wasQuoted = true;
                    return s.Substring(1, s.Length - 2).Replace("''", "'");
                }
            }
            return s;
        }

        private static string UnescapeDouble(string s)
        {
            var sb = new StringBuilder(s.Length);
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                if (c == '\\' && i + 1 < s.Length)
                {
                    char n = s[++i];
                    switch (n)
                    {
                        case 'n': sb.Append('\n'); break;
                        case 't': sb.Append('\t'); break;
                        case 'r': sb.Append('\r'); break;
                        case '"': sb.Append('"'); break;
                        case '\\': sb.Append('\\'); break;
                        default: sb.Append(n); break;
                    }
                }
                else
                {
                    sb.Append(c);
                }
            }
            return sb.ToString();
        }

        // ---- Scalar typing helpers used by the mappers ----

        /// <summary>Interprets a scalar node as a string (null/empty for the YAML null sentinels).</summary>
        public static string AsString(YamlNode node)
        {
            if (node is YamlScalar s)
            {
                if (!s.WasQuoted && (s.Raw == "null" || s.Raw == "~" || s.Raw.Length == 0)) return null;
                return s.Raw;
            }
            return null;
        }

        /// <summary>Interprets a scalar node as a float using invariant culture.</summary>
        public static float AsFloat(YamlNode node, float fallback = 0f)
        {
            if (node is YamlScalar s &&
                float.TryParse(s.Raw, NumberStyles.Float, CultureInfo.InvariantCulture, out var f))
            {
                return f;
            }
            return fallback;
        }

        /// <summary>Interprets a scalar node as a double using invariant culture, without passing through float.</summary>
        public static double AsDouble(YamlNode node, double fallback = 0.0)
        {
            if (node is YamlScalar s &&
                double.TryParse(s.Raw, NumberStyles.Float, CultureInfo.InvariantCulture, out var d))
            {
                return d;
            }
            return fallback;
        }

        /// <summary>Interprets a scalar node as an int using invariant culture.</summary>
        public static int AsInt(YamlNode node, int fallback = 0)
        {
            if (node is YamlScalar s &&
                int.TryParse(s.Raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out var i))
            {
                return i;
            }
            return fallback;
        }

        /// <summary>Interprets a scalar node as a bool (<c>true</c>/<c>false</c>, case-insensitive).</summary>
        public static bool AsBool(YamlNode node, bool fallback = false)
        {
            if (node is YamlScalar s)
            {
                if (string.Equals(s.Raw, "true", StringComparison.OrdinalIgnoreCase)) return true;
                if (string.Equals(s.Raw, "false", StringComparison.OrdinalIgnoreCase)) return false;
            }
            return fallback;
        }

        /// <summary>Reads a sequence-of-scalars node into a string list (empty if absent).</summary>
        public static List<string> AsStringList(YamlNode node)
        {
            var result = new List<string>();
            if (node is YamlSequence seq)
            {
                foreach (var item in seq.Items)
                {
                    var v = AsString(item);
                    if (v != null) result.Add(v);
                }
            }
            return result;
        }
    }
}
