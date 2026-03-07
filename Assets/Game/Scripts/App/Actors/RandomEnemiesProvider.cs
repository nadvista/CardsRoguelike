using Game.App.Actors.Concreete;
using Game.Interfaces.Actors;
using System.Collections.Generic;

namespace Game.App.Actors
{
    public class RandomEnemiesProvider : IActorsProvider
    {
        public struct EnemiesList
        {
            public List<EnemyActor> Enemies;
        }

        private readonly List<EnemyActor> _enemiesList;

        public RandomEnemiesProvider(EnemiesList enemiesList)
        {
            _enemiesList = enemiesList.Enemies;
        }

        public IActor GetNewActor()
        {
            return _enemiesList[UnityEngine.Random.Range(0, _enemiesList.Count)];
        }
    }
}
