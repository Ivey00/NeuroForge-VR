using UnityEngine;

namespace NeuroForge.Laboratory.EDA
{
    public sealed class EDAStudentPoint : MonoBehaviour
    {
        public CleanedStudentRow Record {get;private set;}
        public void Initialize(CleanedStudentRow row){Record=row;}
    }
}
