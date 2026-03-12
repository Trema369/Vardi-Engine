using System.Drawing;
using Silk.NET.Input;
using Silk.NET.Maths;
using Silk.NET.OpenGL;
using Silk.NET.Windowing;

class Program
{
    private static IWindow _window;
    private static GL _gl;
    private static uint vao;
    private static uint vbo;
    private static uint shaderProgram;

    static void Main(string[] args)
    {
        Console.WriteLine("hello world");
        WindowOptions options = WindowOptions.Default with
        {
            Size = new Vector2D<int>(800, 600),
            Title = "Vardi",
        };
        _window = Window.Create(options);

        _window.Load += OnLoad;
        _window.Update += OnUpdate;
        _window.Render += OnRender;
        _window.FramebufferResize += OnFramebufferResize;

        _window.Run();
    }

    private static unsafe void OnLoad()
    {
        _gl = _window.CreateOpenGL();
        _gl.ClearColor(Color.CornflowerBlue);

        IInputContext input = _window.CreateInput();
        string vertSource = File.ReadAllText("Assets/vertex_core.glsl");
        string fragSource = File.ReadAllText("Assets/fragment_core.glsl");

        for (int i = 0; i < input.Keyboards.Count; i++)
            input.Keyboards[i].KeyDown += KeyDown;

        // -------Shader compilation------------

        // vertex shader
        uint vertexShader = _gl.CreateShader(ShaderType.VertexShader);
        _gl.ShaderSource(vertexShader, vertSource);
        _gl.CompileShader(vertexShader);
        CheckShader(_gl, vertexShader, "vertex");

        //fragment shader
        uint fragmentShader = _gl.CreateShader(ShaderType.FragmentShader);
        _gl.ShaderSource(fragmentShader, fragSource);
        _gl.CompileShader(fragmentShader);
        CheckShader(_gl, fragmentShader, "fragment");

        //Shader Program
        shaderProgram = _gl.CreateProgram();
        _gl.AttachShader(shaderProgram, vertexShader);
        _gl.AttachShader(shaderProgram, fragmentShader);
        _gl.LinkProgram(shaderProgram);

        _gl.DeleteShader(vertexShader);
        _gl.DeleteShader(fragmentShader);

        // VAO , VBO
        vao = _gl.GenVertexArray();
        _gl.BindVertexArray(vao);
        // csharpier-ignore
        float[] vertices = {
            -0.5f,  -0.5f, 0.0f,
            0.5f, -0.5f, 0.0f,
            0.0f, 0.5f, 0.0f,
        };

        vbo = _gl.GenBuffer();
        _gl.BindBuffer(BufferTargetARB.ArrayBuffer, vbo);

        fixed (float* buf = vertices)
            _gl.BufferData(
                BufferTargetARB.ArrayBuffer,
                (nuint)(vertices.Length * sizeof(float)),
                buf,
                BufferUsageARB.StaticDraw
            );

        //Attrribute pointers
        _gl.VertexAttribPointer(0, 3, GLEnum.Float, false, 3 * sizeof(float), (void*)0);
        _gl.EnableVertexAttribArray(0);
    }

    private static void OnUpdate(double deltaTime) { }

    private static void OnRender(double deltaTime)
    {
        _gl.Clear(ClearBufferMask.ColorBufferBit);
        _gl.BindVertexArray(vao);
        _gl.UseProgram(shaderProgram);
        _gl.DrawArrays(GLEnum.Triangles, 0, 3);
    }

    //comments
    private static void KeyDown(IKeyboard keyboard, Key key, int keycode)
    {
        if (key == Key.Escape)
            _window.Close();
    }

    private static void CheckShader(GL gl, uint shader, string name)
    {
        gl.GetShader(shader, ShaderParameterName.CompileStatus, out int status);
        if (status == 0)
        {
            string log = gl.GetShaderInfoLog(shader);
            throw new Exception($"{name} shader compile error {log}");
        }
    }

    private static void OnFramebufferResize(Vector2D<int> newSize)
    {
        _gl.Viewport(0, 0, (uint)newSize.X, (uint)newSize.Y);
    }

    private static void CheckProgram(GL gl, uint program) { }
}
