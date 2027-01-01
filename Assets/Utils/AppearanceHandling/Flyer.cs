using System.Collections.Generic;
using UnityEngine;

public class Flyer : PearanceHandler
{
    public ScreenDirection fromDirection;
    public float offset;
    private readonly List<(Transform, float)> affectedTransforms = new();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        foreach(Transform t in transform)
        {
            affectedTransforms.Add((t, (fromDirection == ScreenDirection.Up || fromDirection == ScreenDirection.Down) ? t.localPosition.y : t.localPosition.x));
        }
        if (affectedTransforms.Count > 0)
        {
            foreach ((Transform, float) trans in affectedTransforms)
            {
                switch (fromDirection)
                {
                    case ScreenDirection.Up:
                    case ScreenDirection.Down:
                        trans.Item1.localPosition = new Vector3(trans.Item1.localPosition.x, trans.Item2 + (killObject != null ? 0 : offset * (fromDirection == ScreenDirection.Up ? -1 : 1)), trans.Item1.localPosition.z);
                        break;
                    case ScreenDirection.Left:
                    case ScreenDirection.Right:
                        trans.Item1.localPosition = new Vector3(trans.Item2 + (killObject != null ? 0 : offset * (fromDirection == ScreenDirection.Left ? 1 : -1)), trans.Item1.localPosition.y, transform.localPosition.z);
                        break;
                }
            }
            currentTime = 0;
        }
        else
        {
            if (killObject != null)
            {
                Destroy(killObject);
            }
            else
            {
                Destroy(this);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        currentTime += Time.deltaTime;
        if (killObject == null)
        {
            if (currentTime > time)
            {
                foreach ((Transform, float) trans in affectedTransforms)
                {
                    switch (fromDirection)
                    {
                        case ScreenDirection.Up:
                        case ScreenDirection.Down:
                            trans.Item1.localPosition = new Vector3(trans.Item1.localPosition.x, trans.Item2, trans.Item1.localPosition.z);
                            break;
                        case ScreenDirection.Left:
                        case ScreenDirection.Right:
                            trans.Item1.localPosition = new Vector3(trans.Item2, trans.Item1.localPosition.y, trans.Item1.localPosition.z);
                            break;
                    }
                }
                Destroy(this);
            }
            else
            {
                foreach ((Transform, float) trans in affectedTransforms)
                {
                    float completion = offset * (1 - currentTime / time);
                    switch (fromDirection)
                    {
                        case ScreenDirection.Up:
                        case ScreenDirection.Down:
                            trans.Item1.localPosition = new Vector3(trans.Item1.localPosition.x, trans.Item2 + completion * (fromDirection == ScreenDirection.Up ? -1 : 1), trans.Item1.localPosition.z);
                            break;
                        case ScreenDirection.Left:
                        case ScreenDirection.Right:
                            trans.Item1.localPosition = new Vector3(trans.Item2 + completion * (fromDirection == ScreenDirection.Left ? 1 : -1), trans.Item1.localPosition.y, trans.Item1.localPosition.z);
                            break;
                    }
                }
            }
        }
        else
        {
            if (currentTime > time)
            {
                Destroy(gameObject);
            }
            else
            {
                foreach ((Transform, float) trans in affectedTransforms)
                {
                    float completion = offset * currentTime / time;
                    switch (fromDirection)
                    {
                        case ScreenDirection.Up:
                        case ScreenDirection.Down:
                            trans.Item1.localPosition = new Vector3(trans.Item1.localPosition.x, trans.Item2 + completion * (fromDirection == ScreenDirection.Up ? -1 : 1), trans.Item1.localPosition.z);
                            break;
                        case ScreenDirection.Left:
                        case ScreenDirection.Right:
                            trans.Item1.localPosition = new Vector3(trans.Item2 + completion * (fromDirection == ScreenDirection.Left ? 1 : -1), trans.Item1.localPosition.y, trans.Item1.localPosition.z);
                            break;
                    }
                }
            }
        }
    }
}
