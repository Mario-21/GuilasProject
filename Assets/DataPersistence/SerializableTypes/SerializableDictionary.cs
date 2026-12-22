using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

[System.Serializable]
public class SerializableDictionary<TKey, TValue> : Dictionary<TKey, TValue>, ISerializationCallbackReceiver
{
    [SerializeField] public List<TKey> keys = new List<TKey>();

    [SerializeField] public List<TValue> values = new List<TValue>();

    //Save the dictionary to list
    public void OnBeforeSerialize()
    {
        //
        if (Application.isPlaying)
        {
            keys.Clear();
            values.Clear();
            foreach (KeyValuePair<TKey, TValue> pair in this)
            {
                keys.Add(pair.Key);
                values.Add(pair.Value);
            }
        }
    }

    //Load the Dictionary to List
    public void OnAfterDeserialize()
    {
        this.Clear();
        int count = Mathf.Min(keys.Count, values.Count);

        for (int i = 0; i < count; i++)
        {
            // Evita que Unity crashee al pulsar '+' en el Inspector y duplicar una clave
            if (keys[i] != null && !this.ContainsKey(keys[i]))
            {
                this.Add(keys[i], values[i]);
            }
        }
        /*
        if(keys.Count != values.Count)
        {
            Debug.LogError("Se ha intentado deserealizar un objeto del SerializableDictionary, pero la cantidad de Keys (" + keys.Count + 
                ") no coincide con el numero de values (" + values.Count + ") esto indica que algo ha salido mal");
        }

        int count = Mathf.Min(keys.Count, values.Count);
        for (int i = 0; i < count; i++)
        {
            if (keys[i] == null) continue;
            this[keys[i]] = values[i];
        }

        /*
        for(int i = 0; i < keys.Count; i++)
        {
            this.Add(keys[i], values[i]);
        }*/
    }
}
