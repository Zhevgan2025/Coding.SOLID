namespace Coding.SOLID
{
    internal interface ISingable { void Sing(); }
    internal interface IDanceable { void Dance(); }
    internal interface IWalkable { void Walk(); }
    internal interface IFlyable { void Fly(); }

    internal interface IReproducible
    {
        void SearchForSpause();
        void ProduceEgg();
        void DefendEgg();
    }
}

