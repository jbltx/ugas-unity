using System;
using System.Collections.Generic;
using Jbltx.Ugas.Runtime;

namespace Jbltx.Ugas.Input
{
    /// <summary>
    /// The local players of one machine and the GC each controls (SPEC §11.9). A player is numbered from 0
    /// (its <c>PlayerIndex</c>); it controls at most one GC, and a GC is controlled by at most one player.
    /// A GC that no player controls receives no input. Which GC a player controls is not GC state: it is not
    /// saved (§14) and says nothing about affiliation (§17.2).
    /// </summary>
    /// <remarks>
    /// <see cref="Jbltx.Ugas.Scene.SceneLoader"/> assigns the placements that carry a <c>PlayerIndex</c>
    /// (§18.2); title code may give a player another GC at any time with <see cref="SetControlled"/>
    /// (a respawn, a vehicle, a possessed creature). A <see cref="UgasInputRouter"/> built for a player index
    /// routes to whatever GC that player controls now.
    /// </remarks>
    public sealed class UgasLocalPlayers
    {
        private readonly Dictionary<int, UgasController> _controlled = new Dictionary<int, UgasController>();

        /// <summary>Raised after a player's controlled GC changes: (playerIndex, previous, current).</summary>
        public event Action<int, UgasController, UgasController> ControlChanged;

        /// <summary>The GC player <paramref name="playerIndex"/> controls, or null.</summary>
        public UgasController GetControlled(int playerIndex)
        {
            if (!_controlled.TryGetValue(playerIndex, out var gc)) return null;
            if (gc != null) return gc;
            // Destroyed GC: the player controls nothing, and handlers learn it like any release.
            Commit(playerIndex, null);
            Dispatch();
            // A handler may have given the player a replacement; read the mapping once more. A replacement
            // that is itself destroyed is not chased here (no loop): the next lookup releases it.
            return _controlled.TryGetValue(playerIndex, out var replacement) && replacement != null ? replacement : null;
        }

        /// <summary>The index of the player controlling <paramref name="gc"/>, or -1 when none does.</summary>
        public int PlayerIndexOf(UgasController gc)
        {
            // Reference match, so a destroyed (Unity-null) GC still finds the player it was mapped to.
            if (gc is null) return -1;
            foreach (var pair in _controlled) if (ReferenceEquals(pair.Value, gc)) return pair.Key;
            return -1;
        }

        /// <summary>
        /// Gives player <paramref name="playerIndex"/> control of <paramref name="gc"/> (null releases it).
        /// A GC is controlled by at most one player, so a player that controlled <paramref name="gc"/> before
        /// is released.
        /// </summary>
        /// <remarks>
        /// Every mapping change of one call is committed before any <see cref="ControlChanged"/> is raised;
        /// notifications are queued and raised in order (the released player first, then the assigned one).
        /// A change a handler makes runs after the outer call's mappings are committed, and its notifications
        /// are raised after the ones already queued.
        /// </remarks>
        public void SetControlled(int playerIndex, UgasController gc)
        {
            if (playerIndex < 0) throw new ArgumentOutOfRangeException(nameof(playerIndex), "A PlayerIndex is numbered from 0 (§11.9).");
            if (!(gc is null))
            {
                int other = PlayerIndexOf(gc);
                if (other == playerIndex) return;
                if (other >= 0) Commit(other, null);
            }
            Commit(playerIndex, gc);
            Dispatch();
        }

        /// <summary>Releases <paramref name="gc"/> from the player controlling it, if any.</summary>
        public void Release(UgasController gc)
        {
            int index = PlayerIndexOf(gc);
            if (index < 0) return;
            Commit(index, null);
            Dispatch();
        }

        private struct Change
        {
            public int PlayerIndex;
            public UgasController Previous;
            public UgasController Current;
        }

        private readonly Queue<Change> _pending = new Queue<Change>();
        private bool _dispatching;

        private void Commit(int playerIndex, UgasController gc)
        {
            _controlled.TryGetValue(playerIndex, out var previous);
            if (gc is null) _controlled.Remove(playerIndex);
            else _controlled[playerIndex] = gc;
            // Reference compare: a destroyed previous GC is Unity-null but is still a change to report.
            if (!ReferenceEquals(previous, gc)) _pending.Enqueue(new Change { PlayerIndex = playerIndex, Previous = previous, Current = gc });
        }

        private void Dispatch()
        {
            if (_dispatching) return; // the outer dispatch raises it after the ones already queued
            _dispatching = true;
            try
            {
                while (_pending.Count > 0)
                {
                    var c = _pending.Dequeue();
                    ControlChanged?.Invoke(c.PlayerIndex, c.Previous, c.Current);
                }
            }
            finally
            {
                _dispatching = false;
                _pending.Clear();
            }
        }
    }
}
