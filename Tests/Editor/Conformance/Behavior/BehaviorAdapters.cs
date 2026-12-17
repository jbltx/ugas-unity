using System;
using System.Collections.Generic;

namespace Jbltx.Ugas.Tests.Editor.Conformance.Behavior
{
    /// <summary>A step failed with one of the README's exact error strings.</summary>
    internal sealed class BehaviorError : Exception
    {
        public BehaviorError(string code) : base(code) { }
    }

    /// <summary>The model is not implemented by this runtime yet; the whole scenario cannot run.</summary>
    internal sealed class BehaviorUnsupported : Exception
    {
        public BehaviorUnsupported(string message) : base(message) { }
    }

    /// <summary>Binds one behaviour model (<c>rng</c>, <c>async</c>, <c>prediction</c>) to the runtime.</summary>
    internal interface IBehaviorAdapter
    {
        void Init(Dictionary<string, object> initial);
        /// <summary>Runs one operation; throws <see cref="BehaviorError"/> with the README's error string.</summary>
        void Do(string op, Dictionary<string, object> args);
        /// <summary>Every observation field of the model, emitted after each step.</summary>
        Dictionary<string, object> Observe();
    }

    internal static class BehaviorAdapters
    {
        public static IBehaviorAdapter For(string model)
        {
            switch (model)
            {
                case "rng": return new UnsupportedAdapter("rng: UgasRandom is not ugas-pcg32-v1 (§9.5.1)");
                case "async": return new UnsupportedAdapter("async: no PendingConfirmation activation (§8.8)");
                case "prediction": return new UnsupportedAdapter("prediction: no PredictionClient (§13.8)");
                default: throw new ArgumentException($"unknown behaviour model {model}");
            }
        }

        private sealed class UnsupportedAdapter : IBehaviorAdapter
        {
            private readonly string _reason;
            public UnsupportedAdapter(string reason) { _reason = reason; }
            public void Init(Dictionary<string, object> initial) => throw new BehaviorUnsupported(_reason);
            public void Do(string op, Dictionary<string, object> args) => throw new BehaviorUnsupported(_reason);
            public Dictionary<string, object> Observe() => throw new BehaviorUnsupported(_reason);
        }
    }
}
