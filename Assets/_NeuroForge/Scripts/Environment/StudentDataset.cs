using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace NeuroForge.Laboratory
{
    [CreateAssetMenu(menuName="NeuroForge/Official student dataset")]
    public sealed class StudentDataset : ScriptableObject
    {
        [Serializable] public struct Row
        {
            public readonly int StudyHours,Absences,Result;
            public Row(int hours,int absences,int result){StudyHours=hours;Absences=absences;Result=result;}
        }
        public const string Filename="student_results.xlsx";
        public const string Python="df = pd.read_excel(\"student_results.xlsx\")";
        [SerializeField] TextAsset source;
        public TextAsset Source => source;
        public void Configure(TextAsset csv){source=csv;}
        public IReadOnlyList<Row> Read()
        {
            if(!source)throw new InvalidOperationException("Official dataset source missing");
            var lines=source.text.Trim().Split('\n');var rows=new List<Row>();
            for(int i=1;i<lines.Length;i++){var values=lines[i].Trim().Split(',');if(values.Length!=3)throw new FormatException("Expected three data columns");rows.Add(new Row(int.Parse(values[0],CultureInfo.InvariantCulture),int.Parse(values[1],CultureInfo.InvariantCulture),int.Parse(values[2],CultureInfo.InvariantCulture)));}
            int[,] official={{1,8,0},{2,6,0},{4,3,1},{6,1,1},{8,0,1},{3,5,0},{5,2,1},{2,7,0},{7,1,1},{4,4,1}};
            if(rows.Count!=10)throw new InvalidOperationException("Official dataset must contain exactly 10 observations");
            for(int i=0;i<10;i++)if(rows[i].StudyHours!=official[i,0] || rows[i].Absences!=official[i,1] || rows[i].Result!=official[i,2])throw new InvalidOperationException("Official dataset values/order changed");
            return rows.AsReadOnly();
        }
    }
}
