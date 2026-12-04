namespace TremontWalk.Rendering;

/// <summary>Minecraft-style first person: yaw/pitch + position on XZ ground plane.</summary>
public sealed class FirstPersonCamera
{
    public float X { get; set; }
    public float Y { get; set; } = 1.7f;
    public float Z { get; set; }

    public float Yaw { get; set; }
    public float Pitch { get; set; }

    public float MoveSpeed { get; set; } = 8f;
    public float LookSensitivity { get; set; } = 0.12f;

    public void SetPosition(float x, float y, float z)
    {
        X = x; Y = y; Z = z;
    }

    public void AddLook(float dx, float dy)
    {
        Yaw += dx * LookSensitivity;
        Pitch -= dy * LookSensitivity;
        if (Pitch > 89f) Pitch = 89f;
        if (Pitch < -89f) Pitch = -89f;
    }

    public void Move(float moveX, float moveZ, float dt)
    {
        float yawRad = Yaw * (float)(Math.PI / 180.0);
        float fx = (float)Math.Sin(yawRad);
        float fz = (float)Math.Cos(yawRad);
        float rx = fz;
        float rz = -fx;

        float speed = MoveSpeed * dt;
        X += (fx * moveZ + rx * moveX) * speed;
        Z += (fz * moveZ + rz * moveX) * speed;
    }
}
