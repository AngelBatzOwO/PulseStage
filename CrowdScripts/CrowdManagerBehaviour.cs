using UnityEngine;

public class CrowdManager : MonoBehaviour
{
    public CrowdMemberBehaviour[] crowdMembers;

    public void TriggerBounce()
    {
        foreach (var member in crowdMembers)
        {
            member.Bounce();
        }
    }
}