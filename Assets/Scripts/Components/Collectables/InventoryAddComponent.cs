using Creatures.Character;
using Model.Data;
using Model;
using Model.Definitions.Repositories.Items;
using Utils;
using UnityEngine;

namespace Components.Collectables
{
    public class InventoryAddComponent : MonoBehaviour
    {
        [InventoryId][SerializeField] private string id;
        [SerializeField] private int count;
        [SerializeField] private bool destroyOnSuccess;

        private GameSession session;
        private Vector2 gemPosition;

        private void Start()
        {
            if (id != "Gem" || !destroyOnSuccess) return;

            session = FindObjectOfType<GameSession>();
            gemPosition = transform.position;
            if (session != null && session.Data.CollectedGems.Contains(gemPosition))
            {
                gameObject.SetActive(false);
                Destroy(gameObject);
            }
        }

        public void Add(GameObject go)
        {
            var receiver = go.GetInterface<ICanAddInInventory>();
            if (receiver == null || !receiver.TryAddInInventory(id, count)) return;
            if (!destroyOnSuccess) return;
            if (session != null) session.Data.CollectedGems.Add(gemPosition);

            gameObject.SetActive(false);
            Destroy(gameObject);
        }
    }
}
