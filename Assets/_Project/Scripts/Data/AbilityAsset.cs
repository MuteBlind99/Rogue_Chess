using Chess.Core;
using UnityEngine;

namespace Chess.Data
{
    public abstract class AbilityAsset: ScriptableObject
    {
        public abstract Ability CreateAbility();
    }
}