using Chess.Core;
using UnityEngine;

namespace Chess.Data
{
    [CreateAssetMenu(fileName = "Armored", menuName = "Chess/Abilities/Armored")]
    public class ArmoredAbilityAsset : AbilityAsset
    {
        public override Ability CreateAbility() => new ArmoredAbility();
    }
}