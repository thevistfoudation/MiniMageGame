using System.Collections.Generic;
using System.IO;
using Base.Core.Sound;
using UnityEngine;
using Object = UnityEngine.Object;
using jinLab.Model;
using System.Net.WebSockets;

namespace Controller.LoadData
{
    public class LoadResourceController : SingletonMono<LoadResourceController>
    {
        private Dictionary<string, Object> _resourceCache = new Dictionary<string, Object>();

        private PlayerData _cachedPlayerData;
        private BulletPlayerData _cachedBulletPlayerData;
        private ArcData _cachedArcData;
        private EnemyData _cachedEnemyData;
        private GamePlayData _cachedGamePlayData;

        #region LoadMethod

        private T Load<T>(string path, string fileName) where T : Object
        {
            var fullPath = Path.Combine(path, fileName);
            if (_resourceCache.ContainsKey(fullPath) is false)
            {
                _resourceCache.Add(fullPath, TryToLoad<T>(path, fileName));
            }

            return _resourceCache[fullPath] as T;
        }

        private static T TryToLoad<T>(string path, string fileName) where T : Object
        {
            var fullPath = Path.Combine(path, fileName);
            var result = Resources.Load<T>(fullPath);
            return result;
        }

        #endregion

        #region Public Load Method


        public GameObject LoadPanel(string panelName)
        {
            return Load<GameObject>(ResourcesFolderPath.UiFolder, panelName);
        }

        public AudioClip LoadAudioClip(SoundType soundType)
        {
            return Load<AudioClip>(ResourcesFolderPath.SoundFolder, soundType.ToString());
        }


        #endregion

        #region LoadDataAsset
        public DataSheetContainer LoadSheetData()
        {
            var path = string.Format(ResourcesFolderPath.DataFolder, ResourcesFolderPath.SheetData);
            return Load<DataSheetContainer>(path, "SpreadsheetsContainer");
        }

        public PlayerData LoadPlayerData()
        {
            if (_cachedPlayerData == null)
            {
                _cachedPlayerData = LoadSheetData().Content.playerData[0];
            }
            return _cachedPlayerData;
        }

        public BulletPlayerData LoadBulletPlayerData()
        {
            if (_cachedBulletPlayerData == null)
            {
                _cachedBulletPlayerData = LoadSheetData().Content.bulletPlayerData[0];
            }
            return _cachedBulletPlayerData;
        }

        public ArcData LoadArcData()
        {
            if (_cachedArcData == null)
            {
                _cachedArcData = LoadSheetData().Content.arcData[0];
            }
            return _cachedArcData;
        }

        public EnemyData LoadEnemyData()
        {
            if (_cachedEnemyData == null)
            {
                _cachedEnemyData = LoadSheetData().Content.enemyData[0];
            }
            return _cachedEnemyData;
        }

        public GamePlayData LoadGamePlayData()
        {
            if (_cachedGamePlayData == null)
            {
                _cachedGamePlayData = LoadSheetData().Content.gamePlayData[0];
            }
            return _cachedGamePlayData;
        }

        #endregion
    }
}
