using UnityEngine;

public class MeleeEnemyBase : EnemyBase
{
    private Vector2 detourDirection = Vector2.zero;

    protected override void GetMovementDirection()
    {
        var targetPosition = (Vector2)Target.transform.GetChild(1).position;
        Vector2 mainDirection = targetPosition - Center;
        var angleToTarget = Mathf.Atan2(mainDirection.y, mainDirection.x) * Mathf.Rad2Deg;
        var straightLinecast = Physics2D.Linecast(Center, targetPosition);

        var upperOffsetLine = VectorAngularOffset(Center, targetPosition, 15);
        var lowerOffsetLine = VectorAngularOffset(Center, targetPosition, -15);

        var upperOffsetLinecast = Physics2D.Linecast(Center, upperOffsetLine);
        var lowerOffsetLinecast = Physics2D.Linecast(Center, lowerOffsetLine);

        if (upperOffsetLinecast.collider == null && lowerOffsetLinecast.collider != null)
        {
            //go up;
            detourDirection = VectorAngularOffset(Center, targetPosition, 45) - Center;
        }
        else if (upperOffsetLinecast.collider != null && lowerOffsetLinecast.collider == null)
        {
            //go down;
            detourDirection = VectorAngularOffset(Center, targetPosition, -45) - Center;
        }
        else
            detourDirection = Vector2.zero;

        if (detourDirection != Vector2.zero)
            detourDirection = TreatDetour(mainDirection, detourDirection);
        
        Vector2 finalDirection = mainDirection + detourDirection;
        MoveDestination = finalDirection.normalized;
    }

    private Vector2 TreatDetour(Vector2 mainDirection, Vector2 detour)
    {
        var xDetour = Mathf.Sign(mainDirection.x) == Mathf.Sign(detour.x) ? detour.x : 0f;
        var yDetour = Mathf.Sign(mainDirection.y) == Mathf.Sign(detour.y) ? detour.y : 0f;

        return new Vector2(xDetour, yDetour);
    }

    /// <summary>
    /// Returns a Vector2, with the same magnitude as the origin-destination vector, 
    /// starting at origin and ending at offsetAngle degrees from destination.
    /// </summary>
    /// <param name="origin">The origin position form which the reference vector and the new vector will start.</param>
    /// <param name="destination">The destination position of the original line.</param>
    /// <param name="offsetAngle">The desired offset, in degrees.</param>
    private Vector2 VectorAngularOffset(Vector2 origin, Vector2 destination, float offsetAngle)
    {
        float distance = Vector2.Distance(origin, destination);
        Vector2 direction = destination - origin;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        Vector2 offsetVector = new Vector2(origin.x + distance * Mathf.Cos((angle + offsetAngle) * Mathf.Deg2Rad),
            origin.y + distance * Mathf.Sin((angle + offsetAngle) * Mathf.Deg2Rad));
        return offsetVector;
    }

    private void OnDrawGizmos()
    {
        if (!Target) return;

        Vector2 targetPosition = (Vector2)Target.transform.GetChild(1).position;
        Vector2 mainDirection = (targetPosition - Center);
        var distance = Vector2.Distance(targetPosition, Center);
        var angle = Mathf.Atan2(mainDirection.y, mainDirection.x) * Mathf.Rad2Deg;

        Gizmos.DrawLine(Center, targetPosition);
        Gizmos.color = Color.blue;
        Gizmos.DrawLine(Center, new Vector2(Center.x + distance * Mathf.Cos((angle + 15) * Mathf.Deg2Rad),
            Center.y + distance * Mathf.Sin((angle + 15) * Mathf.Deg2Rad)));
        Gizmos.color = Color.red;
        Gizmos.DrawLine(Center, new Vector2(Center.x + distance * Mathf.Cos((angle - 15) * Mathf.Deg2Rad),
            Center.y + distance * Mathf.Sin((angle - 15) * Mathf.Deg2Rad)));
        Gizmos.color = Color.green;
        Gizmos.DrawLine(Center, detourDirection);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log(collision);
        if (!collision.CompareTag("Enemies")) return;

    }
}
