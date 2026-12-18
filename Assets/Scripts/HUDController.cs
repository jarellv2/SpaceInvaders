using System;
using UnityEngine;

public class HUDController : Observer
{
    private GameManager _gm;

    private int _score = 0;
    private int _highScore = 0;
    private int _lives = 3;
    private int _wave = 1;
    private bool _isGameOver = false;
    private string _stateName = "Active";
    private bool _dllActive = false;

    // Dirty Flag
    private bool _isDirty = true;
    private string _topLine = "";
    private string _bottomLine = "";

    private void Start()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.Attach(this);
        }
    }

    private void OnDisable()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.Detach(this);
        }
    }

    public override void Notify(Subject subject)
    {
        if (_gm == null) _gm = subject.GetComponent<GameManager>();
        if (_gm == null) return;

        _score = _gm.Score;
        _highScore = _gm.HighScore;
        _lives = _gm.Lives;
        _wave = _gm.CurrentWave;
        _isGameOver = _gm.IsGameOver;
        _stateName = _gm.PlayerStateName;
        _dllActive = _gm.IsDllActive;

        _isDirty = true;
    }

    private void Update()
    {
        if (_isDirty)
        {
            _topLine = $"SCORE: {_score}   |   HI-SCORE: {_highScore}   |   WAVE: {_wave}   |   LIVES: {_lives}";
            _bottomLine = $"CANNON STATE: {_stateName}   |   C++ DLL: {(_dllActive ? "ACTIVE" : "READY")}   |   A/D Move, Space Shoot";
            _isDirty = false;
        }
    }

    private void OnGUI()
    {
        GUI.Box(new Rect(10, 10, 620, 65), "SPACE INVADERS");
        GUI.Label(new Rect(22, 32, 600, 20), _topLine);
        GUI.Label(new Rect(22, 50, 600, 20), _bottomLine);

        if (_isGameOver)
        {
            GUI.Box(new Rect(Screen.width / 2 - 110, Screen.height / 2 - 50, 220, 100), "GAME OVER");
            GUI.Label(new Rect(Screen.width / 2 - 70, Screen.height / 2 - 22, 160, 20), $"Final Score: {_score}");
            if (GUI.Button(new Rect(Screen.width / 2 - 60, Screen.height / 2 + 8, 120, 30), "Restart"))
            {
                GameManager.Instance.RestartGame();
            }
        }
    }
}