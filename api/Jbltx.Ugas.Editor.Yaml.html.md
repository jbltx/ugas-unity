# <a id="Jbltx_Ugas_Editor_Yaml"></a> Namespace Jbltx.Ugas.Editor.Yaml

### Classes

 [YamlMapping](Jbltx.Ugas.Editor.Yaml.YamlMapping.md)

An ordered mapping of string keys to child nodes.

 [YamlNode](Jbltx.Ugas.Editor.Yaml.YamlNode.md)

A minimal parsed YAML value: either a scalar (string), a mapping (ordered key/value), or a
sequence (list). The UGAS genre-pack entity files use a regular YAML subset, so this small
model is sufficient and keeps the package dependency-free for entity loading.

 [YamlParseException](Jbltx.Ugas.Editor.Yaml.YamlParseException.md)

Thrown when YAML input uses a construct outside the supported subset.

 [YamlParser](Jbltx.Ugas.Editor.Yaml.YamlParser.md)

A small, dependency-free parser for the regular YAML subset used by the UGAS genre-pack
entity files. It supports:

<ul><li>block mappings (<code>key: value</code>) with 2-space-style indentation,</li><li>block sequences (<code>- item</code>), including <code>- key: value</code> maps inside sequences,</li><li>scalar values (bare or single/double quoted), <code>#</code> comments, and blank lines,</li><li>flow mappings (<code>{a: 1, b: 2}</code>) and flow sequences (<code>[a, b]</code>), nested, and
spanning several lines,</li><li>several documents separated by <code>---</code> (see [ParseAll(string)](Jbltx.Ugas.Editor.Yaml.YamlParser.md#Jbltx_Ugas_Editor_Yaml_YamlParser_ParseAll_System_String_)).</li></ul>

It rejects anchors, aliases, tags, and block scalars (<code>|</code>/<code>&gt;</code>) with a
[YamlParseException](Jbltx.Ugas.Editor.Yaml.YamlParseException.md) so unsupported input fails loudly rather than silently
mis-parsing. For the authoritative JSON schema variants, use Newtonsoft directly instead.

 [YamlScalar](Jbltx.Ugas.Editor.Yaml.YamlScalar.md)

A leaf scalar value, retained as raw text plus a quoted flag for typing decisions.

 [YamlSequence](Jbltx.Ugas.Editor.Yaml.YamlSequence.md)

An ordered sequence of child nodes.
