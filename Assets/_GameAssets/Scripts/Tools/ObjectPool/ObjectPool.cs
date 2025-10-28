using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectPool : MonoBehaviour {

    #region Singleton Interface

    private static ObjectPool _instance;
    public static ObjectPool SharedInstance {
        get { return _instance; }
    }

    /// <summary>
    /// The SharedInstance will allow access to the pool without using external references
    /// Just use it as "ObjectPooler.SharedInstance.GetPooledObject(PREFAB)
    /// The prefab should be the object to pool
    /// </summary>
    void Awake() {
        if (_instance != null && !object.ReferenceEquals(_instance, this)) {
            Debug.LogWarning("ObjectPooler Instance already exists");
            Object.Destroy(this);
            return;
        }
        _instance = this;
    }

    #endregion

    #region Fields

    /// <summary>
    /// This is an editor only collection of entries.
    /// No reason to keep managing this collection once the game starts and having to look back and forth between 2 lists that could accidentally get out of sync.
    /// Instead lets use the 'ListOfObjects' class to track this information once the game starts.
    /// </summary>
    [SerializeField]
    private ObjectPoolItem[] _itemsToPool;

    //The actual objects in the different pools
    [System.NonSerialized]
    private Dictionary<GameObject, ListOfObjects> _pools = new Dictionary<GameObject, ListOfObjects>();

    #endregion

    #region CONSTRUCTOR

    void Start() {
        for (int i = 0; i < _itemsToPool.Length; i++) {
            var item = _itemsToPool[i];
            if (!_pools.ContainsKey(item.objectToPool)) {
                ListOfObjects listOfObjects = new ListOfObjects()
                {
                    Info = item
                };
                for (int j = 0; j < item.amountToPool; j++) {
                    GameObject obj = (GameObject)Instantiate(item.objectToPool);

                    if (item.objectToPool.transform.parent != null) {
                        obj.transform.SetParent(item.objectToPool.transform.parent);
                    } else {
                        obj.transform.SetParent(this.gameObject.transform);
                    }
                    item.parent = obj.transform.parent;

                    obj.SetActive(false);
                    listOfObjects.GOList.Add(obj);

                }
                _pools.Add(item.objectToPool, listOfObjects);
            }
        }
    }

    #endregion

    #region Methods

    /// <summary>
    /// Used to instantiate an object pool by code when needed
    /// </summary>
    /// <param name="objectToPool"> The prefab, or GameObject to pool. A pool of objects using the instance Id as a key will be created</param>
    /// <param name="amount"> how many starting objects do you need created</param>
    /// <param name="shouldResize"> Is this a resizable pool? </param>
    /// <param name="objectParent"> Do you need to set the parent to a specific object? if not, the pool game object will be the default parent</param>
    public void CreateObjectPool(GameObject objectToPool, int amount, bool shouldResize, GameObject objectParent = null) {
        if (!_pools.ContainsKey(objectToPool)) {
            ListOfObjects list = new ListOfObjects()
            {
                Info = new ObjectPoolItem()
                {
                    shouldExpand = shouldResize,
                    amountToPool = amount,
                    objectToPool = objectToPool
                }
            };

            for (int i = 0; i < list.Info.amountToPool; i++) {
                GameObject obj = (GameObject)Instantiate(list.Info.objectToPool);
                if (objectParent != null) {
                    obj.transform.SetParent(objectParent.gameObject.transform);
                } else {
                    obj.transform.SetParent(this.gameObject.transform);
                }

                list.Info.parent = obj.transform.parent;
                obj.SetActive(false);
                list.GOList.Add(obj);
            }
            _pools.Add(objectToPool, list);
        }
    }

    /// <summary>
    /// This will return the object in the pool, using a pool created with a GetInstanceID key.
    /// Maybe a dictionary is better? Still, prefered to used a double list scheme
    /// </summary>
    /// <param name="prefab"></param>
    /// <returns></returns>
    public GameObject GetPooledObject(GameObject prefab) {
        ListOfObjects list;
        if (!_pools.TryGetValue(prefab, out list)) return null;

        for (int i = 0; i < list.GOList.Count; i++) {
            if (!list.GOList[i].activeInHierarchy) {
                return list.GOList[i];
            }
        }
        if (list.Info != null && list.Info.shouldExpand) {
            GameObject obj = (GameObject)Instantiate(list.Info.objectToPool);

            obj.transform.SetParent(list.Info.parent);

            obj.SetActive(false);
            list.GOList.Add(obj);
            return obj;
        }
        return null;
    }
    /// <summary>
    /// Use this instead of a "destroyAfterTime".
    /// </summary>
    /// <param name="go"></param>
    /// <param name="time"></param>
    public void ReturnToPoolTimed(GameObject go, float time) {
        if (go == null) return;

        if (time > 0f)
            this.StartCoroutine(this.DisableGameObject(go, time));
        else
            go.SetActive(false);
    }

    IEnumerator DisableGameObject(GameObject go, float time) {
        yield return new WaitForSeconds(time);
        if (go != null) {
            go.SetActive(false);
        }
    }
    #endregion

    #region Special Types

    [System.Serializable]
    public class ObjectPoolItem {
        public GameObject objectToPool;
        public int amountToPool;
        public bool shouldExpand = true;
        public Transform parent;
    }

    /// <summary>
    /// Internal structure of pools... this should not have been serializable since it never gets serialized!
    /// </summary>
    private class ListOfObjects {
        public List<GameObject> GOList = new List<GameObject>();
        public ObjectPoolItem Info;
    }

    #endregion

}