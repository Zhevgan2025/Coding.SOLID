using System;
using System.Collections.Generic;

namespace Coding.SOLID
{
    internal class BirdHandler
    {
        private readonly IBirdProducer _producer;

        public BirdHandler(IBirdProducer producer)
        {
            _producer = producer;
        }

        public void DoBirdAction()
        {
            var sparrow = _producer.Produce<Sparrow>();
            var pinguin = _producer.Produce<Pinguin>();

            HandleMoves(sparrow);
            HandleMoves(pinguin);

            HandleMultiplies(sparrow);
            HandleMultiplies(pinguin);

            HandleGrowsAChild(sparrow);
            HandleGrowsAChild(pinguin);
        }

        private void HandleMultiplies(ISingable sing, IDanceable dance, IReproducible repro)
        {
            repro.SearchForSpause();
            sing.Sing();
            dance.Dance();
        }

        private void HandleMoves(IWalkable walkable)
        {
            walkable.Walk();
        }

        private void HandleMoves(IWalkable walkable, IFlyable flyable)
        {
            walkable.Walk();
            flyable.Fly();
        }

        private void HandleGrowsAChild(IReproducible bird)
        {
            bird.ProduceEgg();
            bird.DefendEgg();
        }

        private void HandleMoves(Sparrow sparrow) => HandleMoves((IWalkable)sparrow, (IFlyable)sparrow);
        private void HandleMoves(Pinguin pinguin) => HandleMoves((IWalkable)pinguin);

        private void HandleMultiplies(Sparrow sparrow) => HandleMultiplies(sparrow, sparrow, sparrow);
        private void HandleMultiplies(Pinguin pinguin) => HandleMultiplies(pinguin, pinguin, pinguin);
    }
}

