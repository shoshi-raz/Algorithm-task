using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace algorithm
{
    internal class Hash
    {
        private class Obj
        {
            public int Value { get; set; }
            public long UpdateTime { get; set; }
            public Obj(int value,long updateTime) { 
                Value = value;
                UpdateTime = updateTime;
            }
        }

        private Dictionary<int, Obj> t;
        private long clock;
        private long globalUpdateTime;
        private int globalValue;

        public Hash() {
            t = new Dictionary<int, Obj>();
            clock = 0;
            globalUpdateTime = -1;
        }

        //Set(key, val) :
        public void Set(int key, int val) {

            if (t.ContainsKey(key))
            {
                t[key].Value = val;
                t[key].UpdateTime = clock;
            }
            else
            {
                t.Add(key,new Obj(val,clock));
            }
           
            clock++;
        }
        // Get(key):
        public int  Get(int key)
        {
            if (!t.ContainsKey(key))
            {
                throw new KeyNotFoundException("Key is not exist");
            }
            Obj obj = t[key];

            if (obj.UpdateTime < globalUpdateTime)
            {
                return globalValue;
            }

            return obj.Value;
        }

        //SetAll(val):
        public void SetAll(int val) {

            globalValue = val;
            globalUpdateTime = clock;
            clock++;
        }
    }
}
