namespace _Project.Scripts.Domain
{
    public interface IMultimeterCalculator
    {
        MultimeterReadout GetReadout(MultimeterMode mode);
    }
}