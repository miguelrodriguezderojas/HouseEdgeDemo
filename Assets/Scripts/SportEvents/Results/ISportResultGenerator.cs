public interface ISportResultGenerator
{
    SportEventResult Generate(SportEventWinner winner, float dominance);
}