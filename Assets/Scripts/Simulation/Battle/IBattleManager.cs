namespace Balltallion.Simulation.Battle
{
    public interface IBattleManager
    {
        public BattleBall GetCurrentPlayerBall();
        public BattleBall GetCurrentOppBall();
        public void RestartBattle();
    }
}