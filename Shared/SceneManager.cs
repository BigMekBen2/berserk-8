namespace Berserk8;

public interface IScene
{
    void Update(float dt, Dictionary<int, RaylibCoop.ControllerState> input);
    void Render();
    void OnEnter();
    void OnExit();
}

public class SceneManager
{
    private readonly Stack<IScene> _stack = new();
    public IScene Current => _stack.Peek();

    public void Push(IScene scene) { scene.OnEnter(); _stack.Push(scene); }
    public void Pop()              { _stack.Pop().OnExit(); }
    public void Swap(IScene scene) { Pop(); Push(scene); }
}
