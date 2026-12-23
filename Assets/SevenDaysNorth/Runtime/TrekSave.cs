using System;
using System.IO;
using UnityEngine;

namespace SevenDaysNorth
{
    public sealed class TrekSave
    {
        readonly string path;
        public TrekSave(string directory,string name="north-day01.json") => path=Path.Combine(directory,name);

        public bool Write(TrekState value,TrailKit kit,TrekSettings cfg)
        {
            if(!value.Valid(kit,cfg)) return false;
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                string staged=path+".new";
                File.WriteAllText(staged,JsonUtility.ToJson(value,true));
                if(File.Exists(path)) File.Replace(staged,path,path+".bak");
                else File.Move(staged,path);
                return true;
            }
            catch(Exception ex) when(ex is IOException || ex is UnauthorizedAccessException)
            {
                Debug.LogWarning(ex.Message);
                return false;
            }
        }

        public TrekState Read(TrailKit kit,TrekSettings cfg)
        {
            try
            {
                if(!File.Exists(path) || new FileInfo(path).Length>524288) return null;
                var json=File.ReadAllText(path);
                var value=JsonUtility.FromJson<TrekState>(json);
                if(value!=null && !json.Contains("\"boat\"")) value.boat=new BoatState();
                if(value!=null && !json.Contains("\"journey\"")) value.journey=new Journey();
                // Upgrade in memory only. Explicit Save still backs up the old file.
                if(value!=null && value.version==1)
                {
                    value.camp=new CampState();
                    value.version=2;
                }
                if(value!=null && value.version==2 && value.camp?.kitchen!=null)
                {
                    // The old two kits already own the cookware. Only the new
                    // lifted meal state is absent. No new stacks or supplies.
                    value.camp.kitchen.portion=Recipe.None;
                    value.version=3;
                }
                if(value!=null && value.version==3)
                {
                    value.book=new Notebook();
                    value.version=4;
                }
                return value!=null && value.Valid(kit,cfg)?value:null;
            }
            catch(Exception ex) when(ex is IOException || ex is UnauthorizedAccessException || ex is ArgumentException)
            {
                return null;
            }
        }
    }
}
