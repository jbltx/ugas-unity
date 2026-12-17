using System;

namespace Jbltx.Ugas.Prediction
{
    /// <summary>
    /// The deterministic RNG profile <c>ugas-pcg32-v1</c> (SPEC §9.5.1): PCG XSH-RR 64/32 seeded from a
    /// server group <c>Seed</c> and a stream selector <c>Sub</c>. Predicting peers that share the profile,
    /// seed and cursor draw identical values, and reconciliation replay (§13.5) re-draws them.
    /// </summary>
    /// <remarks>
    /// Integer operations only, so the sequence is identical on every platform. A mutable value type:
    /// copying it checkpoints the stream, and <see cref="State"/>, <see cref="Increment"/> and
    /// <see cref="Draws"/> with <see cref="FromState"/> save and restore it explicitly.
    /// </remarks>
    public struct UgasRandom
    {
        /// <summary>The profile this generator implements.</summary>
        public const string Profile = "ugas-pcg32-v1";

        /// <summary>The largest valid <c>Sub</c>; 65535 is the reserved NONE value.</summary>
        public const uint MaxSub = 65534;

        /// <summary>Raw words one <see cref="TryNextInt"/> call may consume before it fails.</summary>
        public const int DefaultWorkBudget = 128;

        private const ulong Multiplier = 6364136223846793005UL;

        /// <summary>The 64-bit generator state.</summary>
        public ulong State { get; private set; }

        /// <summary>The stream increment, <c>(Sub &lt;&lt; 1) | 1</c>.</summary>
        public ulong Increment { get; private set; }

        /// <summary>Raw words consumed, rejected integer candidates included; initialization does not count.</summary>
        public ulong Draws { get; private set; }

        /// <summary>
        /// Creates the stream for <paramref name="seed"/> and <paramref name="sub"/>: state zero, one step,
        /// add the seed, one more step (§9.5.1).
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="sub"/> is above <see cref="MaxSub"/>.</exception>
        public UgasRandom(ulong seed, uint sub = 0)
        {
            if (sub > MaxSub) throw new ArgumentOutOfRangeException(nameof(sub), sub, "Sub ranges from 0 through 65534");
            State = 0;
            Increment = ((ulong)sub << 1) | 1UL;
            Draws = 0;
            Step();
            State += seed;
            Step();
        }

        /// <summary>Restores a stream saved from <see cref="State"/>, <see cref="Increment"/> and <see cref="Draws"/>.</summary>
        /// <exception cref="ArgumentException"><paramref name="increment"/> is even.</exception>
        public static UgasRandom FromState(ulong state, ulong increment, ulong draws)
        {
            if ((increment & 1UL) == 0) throw new ArgumentException("increment must be odd", nameof(increment));
            return new UgasRandom { State = state, Increment = increment, Draws = draws };
        }

        /// <summary>The next raw 32-bit word.</summary>
        public uint NextUInt32()
        {
            Draws++;
            return Step();
        }

        /// <summary><c>(word &gt;&gt; 8) / 2^24</c>: a float in <c>[0, 1)</c>, exact in binary32.</summary>
        public float NextFloat() => (NextUInt32() >> 8) * (1.0f / 16777216.0f);

        /// <summary>A float in <c>[min, max)</c>.</summary>
        public float NextRange(float min, float max) => min + NextFloat() * (max - min);

        /// <summary>
        /// An unbiased int in <c>[minInclusive, maxExclusive)</c> by rejection sampling (§9.5.1).
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">The bounds are outside <c>-2^31 &lt;= min &lt; max &lt;= 2^31</c>; nothing is drawn.</exception>
        /// <exception cref="InvalidOperationException">The work budget ran out (probability below 2^-128).</exception>
        public int NextInt(long minInclusive, long maxExclusive)
        {
            if (!TryNextInt(minInclusive, maxExclusive, out int value))
                throw new InvalidOperationException("RNG work budget exhausted");
            return value;
        }

        /// <summary>
        /// Draws words until one is at least <c>2^32 mod span</c> and returns <c>min + word mod span</c>.
        /// Returns false after <paramref name="workBudget"/> rejected words instead of a biased value;
        /// the rejected words stay drawn.
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">The bounds are outside <c>-2^31 &lt;= min &lt; max &lt;= 2^31</c>; nothing is drawn.</exception>
        public bool TryNextInt(long minInclusive, long maxExclusive, out int value, int workBudget = DefaultWorkBudget)
        {
            if (minInclusive < int.MinValue || maxExclusive > 1L << 31 || minInclusive >= maxExclusive)
                throw new ArgumentOutOfRangeException(nameof(maxExclusive), "invalid integer range");
            ulong span = (ulong)(maxExclusive - minInclusive);
            ulong threshold = (1UL << 32) % span;
            for (int i = 0; i < workBudget; i++)
            {
                uint word = NextUInt32();
                if (word >= threshold)
                {
                    value = (int)(minInclusive + (long)(word % span));
                    return true;
                }
            }
            value = 0;
            return false;
        }

        /// <summary>True with probability <paramref name="chance"/> (e.g. a crit roll); draws nothing outside (0, 1).</summary>
        public bool Chance(float chance)
        {
            if (chance <= 0f) return false;
            if (chance >= 1f) return true;
            return NextFloat() < chance;
        }

        private uint Step()
        {
            ulong old = State;
            State = unchecked(old * Multiplier + Increment);
            uint x = (uint)(((old >> 18) ^ old) >> 27);
            int rotation = (int)(old >> 59);
            return (x >> rotation) | (x << (-rotation & 31));
        }
    }
}
