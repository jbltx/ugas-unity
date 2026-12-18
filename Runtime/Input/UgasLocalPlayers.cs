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
            _controlled.Remove(playerIndex); // destroyed GC: the player controls nothing
            return null;
        }

        /// <summary>The index of the player controlling <paramref name="gc"/>, or -1 when none does.</summary>
        public int PlayerIndexOf(UgasController gc)
        {
            if (gc == null) return -1;
            foreach (var pair in _controlled) if (pair.Value == gc) return pair.Key;
            return -1;
        }

        /// <summary>
        /// Gives player <paramref name="playerIndex"/> control of <paramref name="gc"/> (null releases it).
        /// A GC is controlled by at most one player, so a player that controlled <paramref name="gc"/> before
        /// is released.
        /// </summary>
        public void SetControlled(int playerIndex, UgasController gc)
        {
            if (playerIndex < 0) throw new ArgumentOutOfRangeException(nameof(playerIndex), "A PlayerIndex is numbered from 0 (§11.9).");
            if (gc != null)
            {
                int other = PlayerIndexOf(gc);
                if (other == playerIndex) return;
                if (other >= 0) Set(other, null);
            }
            Set(playerIndex, gc);
        }

        /// <summary>Releases <paramref name="gc"/> from the player controlling it, if any.</summary>
        public void Release(UgasController gc)
        {
            int index = PlayerIndexOf(gc);
            if (index >= 0) Set(index, null);
        }

        private void Set(int playerIndex, UgasController gc)
        {
            _controlled.TryGetValue(playerIndex, out var previous);
            if (gc == null) _controlled.Remove(playerIndex);
            else _controlled[playerIndex] = gc;
            if (previous != gc) ControlChanged?.Invoke(playerIndex, previous, gc);
        }
    }
}
