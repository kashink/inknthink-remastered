using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PipeController : MonoBehaviour
{
    [SerializeField] PipeController destinationPipe;
    [SerializeField] Direction directionToEnter;
    [SerializeField] public Transform firstDest;
    [SerializeField] public Transform secondDest;
    [SerializeField] public Transform exitDest;

    public bool WillEnter(float xInput, float yInput)
    {
        switch (this.directionToEnter)
        {
            case Direction.Left:
                return xInput < 0;
            case Direction.Right:
                return xInput > 0;
            case Direction.Down:
                return true;
            case Direction.Top:
                return true;
        }

        return false;
    }

    public List<Vector3> GetPath()
    {
        return new List<Vector3>
        {
            this.firstDest.position,
            this.secondDest.position,
            this.destinationPipe.secondDest.position,
            this.destinationPipe.firstDest.position,
            this.destinationPipe.exitDest.position
        };
    }
}
