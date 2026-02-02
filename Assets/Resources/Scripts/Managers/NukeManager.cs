using System;
using System.Collections.Generic;
using UnityEngine;

namespace Failteroids
{
    public class NukeManager : MonoBehaviour
    {
        [SerializeField] int MaxNukes;
        [SerializeField] int StartNukes;

        int NukeCount;

        public Action<string> OnNukeUpdate;

        public string NukeText
        {
            get { return $"{NukeCount}/{MaxNukes}"; }
        }

        public void AddNuke()
        {
            if (NukeCount < MaxNukes)
                NukeCount++;

            OnNukeUpdate.Invoke(NukeText);
        }

        public void SetNukes(int quantity)
        {
            NukeCount = Mathf.Min(quantity, MaxNukes);

            OnNukeUpdate.Invoke(NukeText);
        }

        public void SetStartingNukes()
        {
            SetNukes(StartNukes);
        }

        public void UseNuke(bool free)
        {
            Debug.Log("NUKE!!!!!!!");

            if (free || NukeCount > 0)
                NukeEnemies();

            if (!free)
                NukeCount = Mathf.Max(0, NukeCount-1);

            OnNukeUpdate.Invoke(NukeText);
        }


        private void NukeEnemies()
        {
            List<Enemy> tempEnemyList = new();
            tempEnemyList.AddRange(GameObject.FindObjectsByType<Enemy>(FindObjectsSortMode.None));

            foreach (Enemy enemy in tempEnemyList)
            {
                enemy.Die();
                GameManager.getInstance().scoreManager.IncrementScore(enemy.GetScore());
            }

            List<PickUp> tempPickUpList = new();
            tempPickUpList.AddRange(GameObject.FindObjectsByType<PickUp>(FindObjectsSortMode.None));

            foreach (PickUp pickup in tempPickUpList)
            {
                Destroy(pickup.gameObject);
            }

            List<Bullet> tempBulletList = new();
            tempBulletList.AddRange(GameObject.FindObjectsByType<Bullet>(FindObjectsSortMode.None));

            foreach (Bullet bullet in tempBulletList)
            {
                Destroy(bullet.gameObject);
            }
        }
    }
}