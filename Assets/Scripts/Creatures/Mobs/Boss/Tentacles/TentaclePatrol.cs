using System;
using System.Collections;
using Components.ColliderBased;
using UnityEngine;
using Creatures.Mobs.Patrolling;
using UnityEngine.Events;

namespace Creatures.Mobs.Boss.Tentacles
{
    public class TentaclePatrol : Patrol
    {
        [SerializeField] private LayerCheck _groundCheck;
        [SerializeField] private LayerCheck _obstacleCheck;
        [SerializeField] private OnChangeDirection _onChangeDirection;
        [SerializeField] private int _direction;

        public override IEnumerator DoPatrol()
        {
            while (enabled)
            {
                if (_groundCheck.IsTouchingLayer && !_obstacleCheck.IsTouchingLayer)
                {
                    _onChangeDirection?.Invoke(new Vector2(_direction, 0));
                }
                else
                {
                    _direction = -_direction;
                    _onChangeDirection?.Invoke(new Vector2(_direction, 0));
                }

                yield return null;
            }
        }

        [Serializable]
        public class OnChangeDirection : UnityEvent<Vector2>
        {
        }
    }
}