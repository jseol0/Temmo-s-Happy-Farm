using System.Collections.Generic;
using UnityEngine;

public class DataTable<Tkey, Tdata> where Tdata : ScriptableObject, IDataWithKey<Tkey>
{
    private Dictionary<Tkey, Tdata> dic = new(); 

    public void Initialize(List<Tdata> dataList)
    {
        dic.Clear();
        foreach(var data in dataList)
        {
            var key = data.GetKey();
            if(!dic.ContainsKey(key))
            {
                dic.Add(key, data);
            }
            else
            {
                Debug.LogWarning($"{key} : 중복항목이 존재합니다.");
            }
        }
    }

    public bool TryGetData(Tkey key, out Tdata data)
    {
        if(dic.TryGetValue(key, out data))
            return true;

        Debug.LogWarning($"{key} : 데이터가 존재하지 않습니다");
        return false;
    }

    public Dictionary<Tkey, Tdata> GetDictionary() => dic;
}
