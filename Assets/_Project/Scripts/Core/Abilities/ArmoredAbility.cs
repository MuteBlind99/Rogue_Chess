using UnityEngine;

namespace Chess.Core
{
    public class ArmoredAbility : Ability
    {
        public override string Name { get; }
        public override string Description => "Survit à sa première capture";
    }
}
