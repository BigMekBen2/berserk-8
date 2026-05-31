using Raylib_cs;
using RaylibCoop;
using Berserk8.Rendering;

namespace Berserk8.Scenes;

public class TitleScene : IScene
{
    private readonly RaylibCoop.InputManager _inputMgr;
    private readonly SceneManager _scenes;
    private JoinManager _joinMgr = null!;
    private readonly List<BerserkPlayer> _players = new();

    public TitleScene(RaylibCoop.InputManager inputMgr, SceneManager scenes)
    {
        _inputMgr = inputMgr;
        _scenes   = scenes;
    }

    public void OnEnter()
    {
        _players.Clear();
        _joinMgr = new JoinManager(_inputMgr, PanelLayout.ScreenW, PanelLayout.ScreenH, maxPlayers: 8);
        _joinMgr.Open();
        _joinMgr.OnPlayerJoined += OnPlayerJoined;
        _joinMgr.OnPlayerLeft   += OnPlayerLeft;
    }

    public void OnExit()
    {
        _joinMgr.OnPlayerJoined -= OnPlayerJoined;
        _joinMgr.OnPlayerLeft   -= OnPlayerLeft;
        _joinMgr.Close();
    }

    public void Update(float dt, Dictionary<int, ControllerState> input)
    {
        _joinMgr.UpdateWithInput(dt, input);

        // Any confirmed player presses Start → launch game
        foreach (var (id, state) in input)
        {
            var p = _players.FirstOrDefault(x => x.PlayerId == id);
            if (p != null && state.Buttons["start"])
            {
                LaunchGame();
                return;
            }
        }
    }

    public void Render()
    {
        int sw = PanelLayout.ScreenW, sh = PanelLayout.ScreenH;
        int titleFs = (int)(sh * 0.12f);
        string title = "BERSERK-8";
        int tw = Raylib.MeasureText(title, titleFs);
        Raylib.DrawText(title, (sw - tw) / 2, (int)(sh * 0.15f), titleFs, PlayerColors.CrtGreen);

        if (_players.Count > 0)
        {
            int subFs = (int)(sh * 0.04f);
            string sub = "PRESS START TO BEGIN";
            int subW = Raylib.MeasureText(sub, subFs);
            bool blink = (int)(Raylib.GetTime() * 2) % 2 == 0;
            if (blink)
                Raylib.DrawText(sub, (sw - subW) / 2, (int)(sh * 0.45f), subFs, PlayerColors.CrtGreen);
        }

        _joinMgr.Render();
    }

    private void OnPlayerJoined(PlayerProfile profile)
    {
        _players.RemoveAll(p => p.PlayerId == profile.PlayerId);
        _players.Add(new BerserkPlayer
        {
            PlayerId = profile.PlayerId,
            Initials = profile.Initials,
            Color    = profile.Color.ToRaylib(),
        });
    }

    private void OnPlayerLeft(int playerId) =>
        _players.RemoveAll(p => p.PlayerId == playerId);

    private void LaunchGame()
    {
        if (_players.Count == 0) return;
        _scenes.Swap(new GameScene(_inputMgr, _scenes, _players));
    }
}
