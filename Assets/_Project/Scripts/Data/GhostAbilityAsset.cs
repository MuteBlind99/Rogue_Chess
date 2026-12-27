using Chess.Core;
using UnityEngine;

namespace Chess.Data
{
    [CreateAssetMenu(fileName = "Ghost", menuName = "Chess/Abilities/Ghost")]
    public class GhostAbilityAsset :AbilityAsset
    {
        public override Ability CreateAbility() => new GhostAbility();
    }
}