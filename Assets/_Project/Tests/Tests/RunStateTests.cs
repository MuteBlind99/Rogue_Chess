using System;
using Chess.Core;
using Chess.Run;
using NUnit.Framework;

namespace Chess.Core.Tests
{
    public class RunStateTests
    {
        private static readonly PieceDefinition Archbishop = new PieceDefinition(
            "Archevêque", PieceType.Custom, 7, StandardPieces.KnightJumps, StandardPieces.BishopDirections);

        private static readonly PieceDefinition Camel = new PieceDefinition(
            "Chameau", PieceType.Custom, 3,
            new[]
            {
                new Coord(1, 3), new Coord(3, 1), new Coord(3, -1), new Coord(1, -3),
                new Coord(-1, -3), new Coord(-3, -1), new Coord(-3, 1), new Coord(-1, 3)
            },
            null);

        private static readonly PieceDefinition ArmoredRook = new PieceDefinition(
            "Tour blindée", PieceType.Custom, 7, null, StandardPieces.RookDirections,
            new Ability[] { new ArmoredAbility() });

        private static readonly PieceDefinition[] Pool = { Archbishop, Camel, ArmoredRook };

        private static RunState CreateRun(int seed = 42)
        {
            return new RunState(Army.CreateStandard(), Pool, seed);
        }

        [Test]
        public void NewRun_StartsInFirstCombat()
        {
            RunState run = CreateRun();

            Assert.AreEqual(RunStatus.InCombat, run.Status);
            Assert.AreEqual(0, run.CombatIndex);
        }

        [Test]
        public void Losing_EndsRun()
        {
            RunState run = CreateRun();

            run.ReportCombatResult(false);

            Assert.AreEqual(RunStatus.Lost, run.Status);
        }

        [Test]
        public void Winning_OffersTwoDifferentRewards()
        {
            RunState run = CreateRun();

            run.ReportCombatResult(true);

            Assert.AreEqual(RunStatus.ChoosingReward, run.Status);
            Assert.AreEqual(2, run.RewardOptions.Count);
            Assert.AreNotSame(run.RewardOptions[0], run.RewardOptions[1]);
            CollectionAssert.Contains(Pool, run.RewardOptions[0]);
            CollectionAssert.Contains(Pool, run.RewardOptions[1]);
        }

        [Test]
        public void ChooseReward_ReplacesPieceAndStartsNextCombat()
        {
            RunState run = CreateRun();
            run.ReportCombatResult(true);
            PieceDefinition chosen = run.RewardOptions[0];   // gardée AVANT : la liste sera vidée

            run.ChooseReward(0, Coord.Parse("b1"));

            Assert.AreSame(chosen, run.PlayerArmy.At(Coord.Parse("b1")));
            Assert.AreEqual(1, run.CombatIndex);
            Assert.AreEqual(RunStatus.InCombat, run.Status);
            Assert.AreEqual(0, run.RewardOptions.Count);
        }

        [Test]
        public void ChooseReward_OnKing_Throws()
        {
            RunState run = CreateRun();
            run.ReportCombatResult(true);

            Assert.Throws<ArgumentException>(() => run.ChooseReward(0, Coord.Parse("e1")));
        }

        [Test]
        public void ChooseReward_OnEmptySquare_Throws()
        {
            RunState run = CreateRun();
            run.ReportCombatResult(true);

            Assert.Throws<ArgumentException>(() => run.ChooseReward(0, Coord.Parse("e4")));
        }

        [Test]
        public void ChooseReward_DuringCombat_Throws()
        {
            RunState run = CreateRun();

            Assert.Throws<InvalidOperationException>(() => run.ChooseReward(0, Coord.Parse("b1")));
        }

        [Test]
        public void WinningAllCombats_WinsRun()
        {
            RunState run = CreateRun();

            run.ReportCombatResult(true);
            run.ChooseReward(0, Coord.Parse("b1"));
            run.ReportCombatResult(true);
            run.ChooseReward(0, Coord.Parse("g1"));
            run.ReportCombatResult(true);

            Assert.AreEqual(RunStatus.Won, run.Status);
        }

        [Test]
        public void SameSeed_GivesSameRewards()
        {
            RunState first = CreateRun(seed: 7);
            RunState second = CreateRun(seed: 7);

            first.ReportCombatResult(true);
            second.ReportCombatResult(true);

            CollectionAssert.AreEqual(first.RewardOptions, second.RewardOptions);
        }
    }
}