using System;
using System.Collections.Generic;
class CacheManager {
    private static CacheManager cacheMan;
    private Dictionary<string, string> cache = new Dictionary<string, string>();
    private CacheManager() {}
    public static CacheManager Instance {
        get {
            if(cacheMan == null) 
                cacheMan = new CacheManager();

            return cacheMan;
        }
    }
    public void Add(string key, string value) {
        cache[key] = value;
    }
    public string Get(string key) {
        return cache.ContainsKey(key) ? cache[key] : null;
    }
}