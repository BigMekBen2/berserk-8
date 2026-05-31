using Raylib_cs;
using RaylibCoop;
using Berserk8.Scenes;
using Berserk8.Rendering;

Raylib.SetConfigFlags(ConfigFlags.FullscreenMode);
Raylib.InitWindow(PanelLayout.ScreenW, PanelLayout.ScreenH, "BERSERK-8");
Raylib.SetTargetFPS(60);

var inputMgr = new InputManager(maxPlayers: 8);
inputMgr.Initialize();

var scenes = new Berserk8.SceneManager();
scenes.Push(new TitleScene(inputMgr, scenes));

while (!Raylib.WindowShouldClose())
{
    float dt    = Raylib.GetFrameTime();
    var   input = inputMgr.ReadControllers();

    scenes.Current.Update(dt, input);

    Raylib.BeginDrawing();
    Raylib.ClearBackground(Color.Black);
    scenes.Current.Render();
    inputMgr.RenderOverlays();
    Raylib.EndDrawing();
}

inputMgr.Shutdown();
Raylib.CloseWindow();
