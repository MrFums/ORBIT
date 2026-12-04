// SPT 5.0 port: ORBIT calls NavMeshCompat.Raycast because NavMesh.Raycast's icall is dead on the IL2CPP build.
// The harness's NavMesh double keeps Unity's contract, so the stand-in forwards to it (the 4.1 call).
using UnityEngine;
using UnityEngine.AI;

namespace Orbit.Helpers
{
    internal static class NavMeshCompat
    {
        public static bool Raycast(Vector3 sourcePosition, Vector3 targetPosition, out NavMeshHit hit, int areaMask)
            => NavMesh.Raycast(sourcePosition, targetPosition, out hit, areaMask);
    }
}
