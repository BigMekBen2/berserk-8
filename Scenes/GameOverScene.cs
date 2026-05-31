using Raylib_cs;
using RaylibCoop;
using Berserk8.Rendering;

namespace Berserk8.Scenes;

public class GameOverScene : IScene
{
    private readonly RaylibCoop.InputManager _inputMgr;
    private readonly SceneManager _scenes;
    private readonly List<BerserkPlayer> _players;
    private List<BerserkPlayer> _sorted = new();

    public GameOverScene(RaylibCoop.InputManager inputMgr, SceneManager scenes, List<BerserkPlayer> players)
    {
        _inputMgr = inputMgr;
        _scenes   = scenes;
        _players  = players;
    }

    public void OnEnter() =>
        _sorted = _players.OrderByDescending(p => p.Score).ToList();

    public void OnExit() { }

    public void Update(float dt, Dictionary<int, ControllerState> input)
    {
        foreach (var (_, state) in input)
            if (state.Buttons["start"])
                _scenes.Swap(new TitleScene(_inputMgr, _scenes));
    }

    public void Render()
    {
        int sw = PanelLayout.ScreenW, sh = PanelLayout.ScreenH;
        int titleFs = (int)(sh * 0.08f);
        string title = "GAME OVER";
        int tw = Raylib.MeasureText(title, titleFs);
        Raylib.DrawText(title, (sw - tw) / 2, (int)(sh * 0.08f), titleFs, PlayerColors.CrtGreen);

        int rowFs = (int)(sh * 0.045f);
        int startY = (int)(sh * 0.25f);
        for (int i = 0; i < _sorted.Count; i++)
        {
            var p     = _sorted[i];
            string label = string.IsNullOrWhiteSpace(p.Initials)
                ? $"#{i+1}  P{p.PlayerId+1}"
                : $"#{i+1}  {p.Initials.Trim()} P{p.PlayerId+1}";
            string score  = p.Score.ToString("D6");
            int lw = Raylib.MeasureText(label, rowFs);
            Raylib.DrawText(label, (sw - lw) / 2, startY + i * (rowFs + 12), rowFs, p.Color);
            int sw2 = Raylib.MeasureText(score, rowFs);
            Raylib.DrawText(score, (sw + lw) / 2 + 20, startY + i * (rowFs + 12), rowFs, PlayerColors.CrtGreen);
        }

        int subFs = (int)(sh * 0.035f);
        string sub = "PRESS START TO PLAY AGAIN";
        bool blink = (int)(Raylib.GetTime() * 2) % 2 == 0;
        if (blink)
        {
            int subW = Raylib.MeasureText(sub, subFs);
            Raylib.DrawText(sub, (sw - subW) / 2, (int)(sh * 0.85f), subFs, PlayerColors.CrtGreen);
        }
    }
}
