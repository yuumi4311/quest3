using System.IO;
using UnityEngine;

public class VRLogger : MonoBehaviour
{
    public Transform rightHand;
    public Transform ball;
    public Transform target;

    private StreamWriter writer;
    private Vector3 prevHandPos;
    private Vector3 prevBallPos;

    void Start()
    {
        string path = Application.persistentDataPath + "/log.csv";
        writer = new StreamWriter(path);

        writer.WriteLine("time,hand_x,hand_y,hand_z,hand_vx,hand_vy,hand_vz,ball_x,ball_y,ball_z,ball_vx,ball_vy,ball_vz");

        Debug.Log("Log Path: " + path);
    }

    void Update()
    {
        float t = Time.time;

        Vector3 handPos = rightHand.position;
        Vector3 ballPos = ball.position;

        Vector3 handVel = (handPos - prevHandPos) / Time.deltaTime;
        Vector3 ballVel = (ballPos - prevBallPos) / Time.deltaTime;

        string line = string.Format(
            "{0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12}",
            t,
            handPos.x, handPos.y, handPos.z,
            handVel.x, handVel.y, handVel.z,
            ballPos.x, ballPos.y, ballPos.z,
            ballVel.x, ballVel.y, ballVel.z
        );

        writer.WriteLine(line);

        prevHandPos = handPos;
        prevBallPos = ballPos;
    }

    void OnApplicationQuit()
    {
        writer.Flush();
        writer.Close();
    }
}