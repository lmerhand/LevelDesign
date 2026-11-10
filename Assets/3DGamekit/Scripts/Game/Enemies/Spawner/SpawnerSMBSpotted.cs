using UnityEngine;

namespace Gamekit3D
{
    public class SpawnerSMBSpotted : SceneLinkedSMB<SpawnerBehaviour>
    {
        public override void OnSLStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
            m_MonoBehaviour.Spotted();
        }
    }
}