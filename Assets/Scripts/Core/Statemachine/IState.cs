namespace Core.Statemachine {
    public interface IState {
        void Enter(); // Roda 1 vez quando o estado Começa
        void Tick(); // Roda em todos os frames
        void Exit(); // Roda uma vez quando o estado Termina
    }
}