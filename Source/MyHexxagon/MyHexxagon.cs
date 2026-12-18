#region Copyright (C) 2005-2011 Team MediaPortal

/* 
 *      Copyright (C) 2005-2011 Team MediaPortal
 *      http://www.team-mediaportal.com
 *
 *  This Program is free software; you can redistribute it and/or modify
 *  it under the terms of the GNU General Public License as published by
 *  the Free Software Foundation; either version 2, or (at your option)
 *  any later version.
 *   
 *  This Program is distributed in the hope that it will be useful,
 *  but WITHOUT ANY WARRANTY; without even the implied warranty of
 *  MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the
 *  GNU General Public License for more details.
 *   
 *  You should have received a copy of the GNU General Public License
 *  along with GNU Make; see the file COPYING. If not, write to
 *  the Free Software Foundation, 675 Mass Ave, Cambridge, MA 02139, USA. 
 *  http://www.gnu.org/copyleft/gpl.html
 *
 */

#endregion

using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;
using MediaPortal.GUI.Library;
using MediaPortal.Dialogs;
using MediaPortal.Util;
using MediaPortal.Configuration;

namespace Hexxagon
{
  [PluginIcons("Hexxagon.hexxagon.png", "Hexxagon.hexxagonDisabled.png")]
  public class HexxagonGUI : GUIWindow, ISetupForm
  {
    #region enums

    private enum Level
    {
      Easy = 0,
      Medium = 1,
      Hard = 2
    }

    private enum Mode
    {
      PlayerVsComputer = 0,
      PlayerVsPlayer = 1
    }

    #endregion

    #region SkinControl

    [SkinControlAttribute(2)]
    protected GUIButtonControl btnStart = null;
    [SkinControlAttribute(3)]
    protected GUIButtonControl btnMode = null;
    [SkinControlAttribute(4)]
    protected GUIButtonControl btnLevel = null;
    [SkinControlAttribute(5)]
    protected GUICheckButton btnSound = null;
    [SkinControlAttribute(6)]
    protected GUIButtonControl btnWhatsThis = null;

    [SkinControlAttribute(10)]
    protected GUIButtonControl btnUndo = null;
    [SkinControlAttribute(15)]
    protected GUIButtonControl btnBoard = null;

    #endregion

    #region Private variables

    Level _currentLevel = Level.Easy;
    Mode _currentMode = Mode.PlayerVsComputer;
    bool _soundOn = true;

    int ActPly = 0;      // actual player

    int player = 4;      // constant player
    int computer = 6;    // constant computer

    int wait = 0;        // init wait timer for computer

    int time = 0;        // timer for game
    int boardNo = 1;     // default board 

    int[] time_rec = { 999, 999, 999, 999, 999 };

    // init board
    static int[] board =    {0,0,0,0,0,0,0,0,0,0,  // 0-9
                         0,0,0,0,0,0,0,0,0,0,  //10-19
                         0,0,1,1,1,1,1,0,0,0,  //20-29
                         0,0,1,1,1,1,1,1,0,0,  //30-39
                         0,0,1,1,1,1,1,1,1,0,  //40-49
                         0,0,1,1,1,1,1,1,1,1,  //50-59
                         0,0,1,1,1,1,1,1,1,1,  //60-69
                         1,0,0,1,1,1,1,1,1,1,  //70-79
                         1,0,0,0,1,1,1,1,1,1,  //80-89
                         1,0,0,0,0,1,1,1,1,1,  //90-99
                         1,0,0,0,0,0,1,1,1,1,  //100-109
                         1,0,0,0,0,0,0,0,0,0,  //110-119
                         0,0,0,0,0,0,0,0,0,0,  //120-129
                         0,0,0};               //130-132

    int[,] rem_board = new int[80, 140];

    // distances for moves
    int[] MoveDouble = { 10, 11, 1, -10, -11, -1 };
    int[] MoveJump = { 9, 20, 21, 22, 12, 2, -9, -20, -21, -22, -12, -2 };

    // last selected move
    int lastHexx = 0;

    // init counter
    int cntPly1 = 0;
    int cntPly2 = 0;
    int round = 1;

    // some help arrays for draw the board
    int[] Draw = { 22, 32, 42, 52, 62, 73, 84, 95, 106 };
    int[] DrawCnt = { 5, 6, 7, 8, 9, 8, 7, 6, 5 };

    // values on the baord
    // Off Double Jump On1 On1Select On2 On2Select
    // 1   2      3    4   5         6   7

    private int[] ani01 = { 0, 0, 0, 0, 0, 0, 0, 0 };
    //           possible moves 0-5, player 6 , cnt 7 
    private int[] ani02 = { 0, 0, 0 };
    //           last move, player, counter

    // game ticker for the computer
    private System.Windows.Forms.Timer _Game = new System.Windows.Forms.Timer();

    #endregion

    #region ISetupForm Members

    // Returns the name of the plugin which is shown in the plugin menu 
    public string PluginName()
    {
      return "Hexxagon";
    }

    // Returns the description of the plugin is shown in the plugin menu 
    public string Description()
    {
      return "Hexxagon is one of the most popular animated board games of strategy";
    }

    // Returns the author of the plugin which is shown in the plugin menu 
    public string Author()
    {
      return "Mark Koenig (kroko) 2009";
    }

    // show the setup dialog 
    public void ShowPlugin()
    {
      MessageBox.Show("Nothing to configure, this is just an example");
    }

    // Indicates whether plugin can be enabled/disabled 
    public bool CanEnable()
    {
      return true;
    }

    // get ID of windowplugin belonging to this setup 
    public int GetWindowId()
    {
      return 1234711;
    }

    // Indicates if plugin is enabled by default; 
    public bool DefaultEnabled()
    {
      return true;
    }

    // indicates if a plugin has its own setup screen 
    public bool HasSetup()
    {
      return false;
    }

    /// <summary> 
    /// If the plugin should have its own button on the main menu of MediaPortal then it 
    /// should return true to this method, otherwise if it should not be on home 
    /// it should return false 
    /// </summary> 
    /// <param name="strButtonText">text the button should have</param> 
    /// <param name="strButtonImage">image for the button, or empty for default</param> 
    /// <param name="strButtonImageFocus">image for the button, or empty for default</param> 
    /// <param name="strPictureImage">subpicture for the button or empty for none</param> 
    /// <returns>true : plugin needs its own button on home 
    /// false : plugin does not need its own button on home</returns> 
    public bool GetHome(out string strButtonText, out string strButtonImage, out string strButtonImageFocus, out string strPictureImage)
    {
      strButtonText = Hexxagon.GUILocalizeStrings.Get(0);
      strButtonImage = String.Empty;
      strButtonImageFocus = String.Empty;
      strPictureImage = @"hover_my hexxagon.png";
      return true;
    }

    #endregion

    #region Overrides

    public override int GetID
    {
      get
      {
        return 1234711;
      }
      set
      {
        base.GetID = value;
      }
    }

    public override bool Init()
    {
      Hexxagon.GUILocalizeStrings.Load(GUILocalizeStrings.CurrentLanguage());

      bool result = Load(GUIGraphicsContext.Skin + @"\MyHexxagon.xml");
      return result;
    }

    protected override void OnPageLoad()
    {
      GUIPropertyManager.SetProperty("#currentmodule", "Hexxagon");

      if (btnStart == null) btnStart = GetControl(2) as GUIButtonControl;
      if (btnMode == null) btnMode = GetControl(3) as GUIButtonControl;
      if (btnLevel == null) btnLevel = GetControl(4) as GUIButtonControl;
      if (btnSound == null) btnSound = GetControl(5) as GUICheckButton;
      if (btnWhatsThis == null) btnWhatsThis = GetControl(6) as GUIButtonControl;
      if (btnUndo == null) btnUndo = GetControl(10) as GUIButtonControl;
      if (btnBoard == null) btnBoard = GetControl(15) as GUIButtonControl;

      MediaPortal.GUI.Library.Log.Info("MyHexx: step nav");
      SetNavigation();  // set standard navigation
      MediaPortal.GUI.Library.Log.Info("MyHexx: step level");
      ///ResetBoard();     // reset board all visible
      SetLevel();       // set stones acc board
      MediaPortal.GUI.Library.Log.Info("MyHexx: step timer");

      // start game ticker
      _Game.Interval = 100;
      _Game.Tick += new EventHandler(_Game_Tick);
      _Game.Start();

      MediaPortal.GUI.Library.Log.Info("MyHexx: step disable");
      // Disable level control
      GUIControl.DisableControl(GetID, btnLevel.GetID);

      MediaPortal.GUI.Library.Log.Info("MyHexx: step count");
      Count();
      MediaPortal.GUI.Library.Log.Info("MyHexx: step update");
      UpdateBoard();
      MediaPortal.GUI.Library.Log.Info("MyHexx: step labels0 btnStart={0} btnSound={1} btnWhatsThis={2} btnUndo={3}", btnStart != null, btnSound != null, btnWhatsThis != null, btnUndo != null);

      // set localized labels for static controls
      GUIPropertyManager.SetProperty("#header_label", Hexxagon.GUILocalizeStrings.Get(0)); // MyHexxagon
      MediaPortal.GUI.Library.Log.Info("MyHexx: step label1");
      GUIControl.SetControlLabel(GetID, btnStart.GetID, Hexxagon.GUILocalizeStrings.Get(1)); // New Game
      MediaPortal.GUI.Library.Log.Info("MyHexx: step label2");
      GUIControl.SetControlLabel(GetID, btnSound.GetID, Hexxagon.GUILocalizeStrings.Get(9)); // Sounds
      MediaPortal.GUI.Library.Log.Info("MyHexx: step label3");
      GUIControl.SetControlLabel(GetID, btnWhatsThis.GetID, Hexxagon.GUILocalizeStrings.Get(31)); // What is MyHexxagon?
      MediaPortal.GUI.Library.Log.Info("MyHexx: step label4");
      GUIControl.SetControlLabel(GetID, btnUndo.GetID, Hexxagon.GUILocalizeStrings.Get(8)); // Undo
      MediaPortal.GUI.Library.Log.Info("MyHexx: step buttons");
      UpdateButtonStates();
      MediaPortal.GUI.Library.Log.Info("MyHexx: step done");

      base.OnPageLoad();

      _initialFocusDone = false;
    }

    protected override void OnPageDestroy(int new_windowId)
    {
      _Game.Stop();
      _Game.Tick -= new EventHandler(_Game_Tick);
    }

    protected override void OnClicked(int controlId, GUIControl control, MediaPortal.GUI.Library.Action.ActionType actionType)
    {
      if (control == btnStart)
        OnBtnStart();
      else if (control == btnLevel)
        OnBtnLevel();
      else if (control == btnMode)
        OnBtnMode();
      else if (control == btnSound)
        OnBtnSound();
      else if (control == btnWhatsThis)
        OnBtnWhatsThis();
      else if (control == btnUndo)
        OnBtnUndo();
      else if (control == btnBoard)
        OnBtnBoard();

      // check if some has clicked
      if (board[controlId] == ActPly)
      {
        if (ActPly == 4 || (ActPly == 6 && _currentMode == Mode.PlayerVsPlayer))
        {
          Select(ActPly, controlId);
        }
      }
      if (board[controlId] == 2 || board[controlId] == 3)
        Move(ActPly, controlId);
    }

    #endregion

    #region Implementation

    private void OnBtnStart()
    {
      ActPly = 4; // Player 1 starts
      round = 1;  // reset round counter

      time = 0;

      ResetBoard();
      SetLevel();
      SetStones();

      Count();

      for (int i = 0; i < 133; i++)
      {
        rem_board[0, i] = board[i];
      }

      // draw field
      UpdateBoard();

      UpdateButtonStates();
      MediaPortal.GUI.Library.Log.Info("MyHexx: new game started (mode={0}, level={1}, round={2})", _currentMode, _currentLevel, round);
    }

    private void OnBtnLevel()
    {
      //Choose level for the game
      if (!(ActPly == 0 || (round == 1 && ActPly == player)))
        return;

      switch (_currentLevel)
      {
        case Level.Easy:
          _currentLevel = Level.Medium;
          break;
        case Level.Medium:
          _currentLevel = Level.Hard;
          break;
        case Level.Hard:
          _currentLevel = Level.Easy;
          break;
      }

      UpdateButtonStates();
    }

    private void OnBtnMode()
    {
      //Choose mode for the game
      if (!(ActPly == 0 || (round == 1 && ActPly == player)))
        return;

      switch (_currentMode)
      {
        case Mode.PlayerVsComputer:
          _currentMode = Mode.PlayerVsPlayer;
          break;
        case Mode.PlayerVsPlayer:
          _currentMode = Mode.PlayerVsComputer;
          break;
      }

      UpdateButtonStates();
    }

    private void OnBtnSound()
    {
      _soundOn = btnSound.Selected;
      UpdateButtonStates();
    }

    private void OnBtnWhatsThis()
    {
      GUIDialogText dlg = (GUIDialogText)GUIWindowManager.GetWindow((int)GUIWindow.Window.WINDOW_DIALOG_TEXT);
      dlg.SetHeading(Hexxagon.GUILocalizeStrings.Get(31)); // help dialog heading
      dlg.SetText(Hexxagon.GUILocalizeStrings.Get(32)); // help dialog text
      dlg.DoModal(GetID);
    }

    private void OnBtnUndo()
    {
      if (round <= 1)
        return;

      for (int i = 0; i < 133; i++)
      {
        board[i] = rem_board[round - 2, i];
      }
      round = round - 1;
      ActPly = player;
      Count();
      UpdateBoard();

      UpdateButtonStates();
    }

    private void OnBtnBoard()
    {
      //Choose mode for the game
      if (!(ActPly == 0 || (round == 1 && ActPly == player)))
        return;

      switch (boardNo)
      {
        case 1:
          boardNo = 2;
          break;
        case 2:
          boardNo = 3;
          break;
        case 3:
          boardNo = 4;
          break;
        case 4:
          boardNo = 5;
          break;
        case 5:
          boardNo = 1;
          break;
      }

      ResetBoard();
      SetLevel();
      Count();
      UpdateBoard();

      UpdateButtonStates();
    }

    private void OnRenderSound(string strFilePath)
    {
      if (_soundOn)
      {
        MediaPortal.Util.Utils.PlaySound(strFilePath, false, true);
      }
    }

    private void UpdateButtonStates()
    {
      // enable/disable buttons
      btnSound.Selected = _soundOn;
      //btnMode.Disabled = (Player != 0);
      //btnStart.Disabled = (Player != 0);
      //btnLevel.Disabled = ((Player != 0) || (_currentMode == Mode.PlayerVsPlayer));

      // refresh label for btnLevel
      string strLine = Hexxagon.GUILocalizeStrings.Get(10); // Level:
      switch (_currentLevel)
      {
        case Level.Easy:
          strLine += Hexxagon.GUILocalizeStrings.Get(11); // easy
          break;
        case Level.Medium:
          strLine += Hexxagon.GUILocalizeStrings.Get(12); // medium
          break;
        case Level.Hard:
          strLine += Hexxagon.GUILocalizeStrings.Get(13); // difficult
          break;
      }
      GUIControl.SetControlLabel(GetID, btnLevel.GetID, strLine);

      // refresh label for btnMode
      strLine = Hexxagon.GUILocalizeStrings.Get(20); // Mode: Play vs
      switch (_currentMode)
      {
        case Mode.PlayerVsComputer:
          strLine += Hexxagon.GUILocalizeStrings.Get(21); // Comp
          break;
        case Mode.PlayerVsPlayer:
          strLine += Hexxagon.GUILocalizeStrings.Get(22); // Player
          break;
      }
      GUIControl.SetControlLabel(GetID, btnMode.GetID, strLine);

      // refresh label for btnBoard
      GUIControl.SetControlLabel(GetID, btnBoard.GetID, Hexxagon.GUILocalizeStrings.Get(7) + ": " + boardNo.ToString()); // Board: 1
    }

    #endregion

    public override void Dispose()
    {
      base.Dispose();
      _Game.Stop();
      _Game.Tick -= new EventHandler(_Game_Tick);
    }

    private bool _initialFocusDone;

    private void _Game_Tick(object sender, EventArgs e)
    {
      if (!_initialFocusDone && GUIWindowManager.ActiveWindow == GetID)
      {
        GUIControl.FocusControl(GetID, btnStart.GetID);
        _initialFocusDone = true;
      }

      if ((ActPly > 0) && (round > 1))
        time++;
      if (round <= 1)
        time = 0;

      GUIPropertyManager.SetProperty("#Time", Hexxagon.GUILocalizeStrings.Get(4) + ": " + (time / 10).ToString() + "s");  // Time: 5s

      UpdateButtonStates();
      if ((round > 1) && (ActPly != 0))
      {
        GUIControl.EnableControl(GetID, btnUndo.GetID); // Undo
      }
      else
      {
        GUIControl.DisableControl(GetID, btnUndo.GetID); // Undo
      }

      // wait some time
      if (wait > 0)
        wait = wait - 1;

      if (wait == 0 && ActPly == computer)
      {
        if (_currentMode == Mode.PlayerVsComputer)
          // move the computer
          CompSelect();
      }

      // ------------------------------------------------
      // animation 01

      if ((ani01[0] != 0) && (ani01[7] > 0))
      {
        int tmp;
        // select different color
        if (board[ani01[0]] == player)
        {
          tmp = computer;
        }
        else
        {
          tmp = player;
        }

        // last animation
        if (ani01[7] == 1)
        {
          tmp = ani01[06];
        }

        // set board take over
        for (int i = 0; i < 6; i++)
        {
          if (board[ani01[i]] != 0)
          {
            board[ani01[i]] = tmp;
          }
        }
        UpdateBoard();
        ani01[7]--;
      }
      // ------------------------------------------------
      // animation 02

      if ((ani02[0] != 0) && (ani02[2] > 0))
      {
        int tmp;
        // select different
        if (board[ani02[0]] != 1)
        {
          tmp = 1;
        }
        else
        {
          tmp = ani02[1];
        }

        // last animation
        if (ani02[2] == 1)
        {
          tmp = ani02[01];
        }

        board[ani02[0]] = tmp;

        UpdateBoard();
        ani02[2]--;

      }

    }

    private void UpdateBoard()
    {
      string xPath = "";

      using (MediaPortal.Profile.Settings xmlreader = new MediaPortal.Profile.Settings(Config.GetFile(Config.Dir.Config, "MediaPortal.xml")))
      {
        xPath = xmlreader.GetValue("skin", "name");
        xPath = Config.GetFolder(MediaPortal.Configuration.Config.Dir.Skin) + "\\" + xPath + "\\Media\\Hexxagon\\";
      }

      // draw the board
      for (int i = 22; i < 111; i++)
      {
        if (board[i] == 1)
        {
          GUIPropertyManager.SetProperty("#F" + i, xPath + "MyHexx01F.png");
          GUIPropertyManager.SetProperty("#NF" + i, xPath + "MyHexx01.png");
        }
        if (board[i] == 2)
        {
          GUIPropertyManager.SetProperty("#F" + i, xPath + "MyHexx02F.png");
          GUIPropertyManager.SetProperty("#NF" + i, xPath + "MyHexx02.png");
        }
        if (board[i] == 3)
        {
          GUIPropertyManager.SetProperty("#F" + i, xPath + "MyHexx03F.png");
          GUIPropertyManager.SetProperty("#NF" + i, xPath + "MyHexx03.png");
        }
        if (board[i] == 4)
        {
          GUIPropertyManager.SetProperty("#F" + i, xPath + "MyHexx04F.png");
          GUIPropertyManager.SetProperty("#NF" + i, xPath + "MyHexx04.png");
        }
        if (board[i] == 5)
        {
          GUIPropertyManager.SetProperty("#F" + i, xPath + "MyHexx05F.png");
          GUIPropertyManager.SetProperty("#NF" + i, xPath + "MyHexx05.png");
        }
        if (board[i] == 6)
        {
          GUIPropertyManager.SetProperty("#F" + i, xPath + "MyHexx06F.png");
          GUIPropertyManager.SetProperty("#NF" + i, xPath + "MyHexx06.png");
        }
        if (board[i] == 7)
        {
          GUIPropertyManager.SetProperty("#F" + i, xPath + "MyHexx07F.png");
          GUIPropertyManager.SetProperty("#NF" + i, xPath + "MyHexx07.png");
        }
        if (board[i] == 10)
        {
          GUIPropertyManager.SetProperty("#F" + i, xPath + "MyHexx0X.png");
          GUIPropertyManager.SetProperty("#NF" + i, xPath + "MyHexx0X.png");
        }
        if (ActPly == 4)
          GUIPropertyManager.SetProperty("#Player", Hexxagon.GUILocalizeStrings.Get(2) + " 1"); // PLAYER 1
        if (ActPly == 6)
          GUIPropertyManager.SetProperty("#Player", Hexxagon.GUILocalizeStrings.Get(2) + " 2"); // PLAYER 2
        if (ActPly == 0)
          GUIPropertyManager.SetProperty("#Player", Hexxagon.GUILocalizeStrings.Get(6)); // GAME OVER

        // display counter and so on
        GUIPropertyManager.SetProperty("#Round", Hexxagon.GUILocalizeStrings.Get(5) + "1"); // Round: 1
        GUIPropertyManager.SetProperty("#Ply1.Count", cntPly1.ToString());
        GUIPropertyManager.SetProperty("#Ply2.Count", cntPly2.ToString());

        int p1 = (100 * cntPly1 / 58);
        int p2 = (100 * cntPly2 / 58);

        GUIPropertyManager.SetProperty("#Round", Hexxagon.GUILocalizeStrings.Get(5) + round.ToString()); // Round: 
        GUIPropertyManager.SetProperty("#Ply1.Percentage", p1.ToString());
        GUIPropertyManager.SetProperty("#Ply2.Percentage", p2.ToString());
      }
    }

    private void Select(int ply, int pos)
    {
      // not game over
      if (ActPly != 0)
      {
        // remember selected pos
        lastHexx = pos;
        // reset old selection
        for (int i = 22; i < 111; i++)
        {
          if (board[i] == 2)
            board[i] = 1;
          if (board[i] == 3)
            board[i] = 1;
          if (board[i] == 5)
            board[i] = 4;
          if (board[i] == 7)
            board[i] = 6;
        }
        // display selected pos
        board[pos] = ply + 1;
        OnRenderSound("HexxSelect.wav");
        // draw selection for double
        for (int i = 0; i < 6; i++)
        {
          // if not occupied and visible
          if (board[pos + MoveDouble[i]] == 1)
            board[pos + MoveDouble[i]] = 2;
        }
        // draw selection for jumpe
        for (int i = 0; i < 12; i++)
        {
          // if not occupied and visible
          if (board[pos + MoveJump[i]] == 1)
            board[pos + MoveJump[i]] = 3;
        }
        UpdateBoard();
      }
    }

    private void Move(int ply, int pos)
    {
      if (board[pos] == 2)
      {
        // double
        board[pos] = ply;

        ani02[0] = pos;
        ani02[1] = ply;
        ani02[2] = 10;

        Check(ply, pos);
        OnRenderSound("HexxDouble.wav");
      }
      if (board[pos] == 3)
      {
        // jump
        board[lastHexx] = 1;
        board[pos] = ply;

        ani02[0] = pos;
        ani02[1] = ply;
        ani02[2] = 10;

        Check(ply, pos);
        OnRenderSound("HexxMove.wav");
      }
      // clear selection on the board
      for (int i = 22; i < 111; i++)
      {
        if (board[i] == 2)
          board[i] = 1;
        if (board[i] == 3)
          board[i] = 1;
        if (board[i] == 5)
          board[i] = 4;
        if (board[i] == 7)
          board[i] = 6;
      }

      // reset last stored
      lastHexx = 0;

      NextPlayer();
      UpdateBoard();
    }

    private void Check(int ply, int pos)
    {
      int cnt = 0;
      // reset ani
      for (int i = 0; i < 6; i++)
      {
        ani01[i] = 0;
      }
      // remember player
      ani01[6] = ply;

      // after move turn arround all surrounding tokens
      for (int i = 0; i < 6; i++)
      {
        int next = ply + 2;
        if (next > 6) next = 4;

        if (board[pos + MoveDouble[i]] == next)
        {
          //SetFlowDirection board
          board[pos + MoveDouble[i]] = ply;
          // set values for animation
          ani01[7] = 10; // counter for animation
          ani01[cnt] = pos + MoveDouble[i];
          cnt++;
        }
      }
    }

    private void NextPlayer()
    {
      if (ActPly == 4)
      {
        ActPly = 6;
        wait = 25;
      }
      else
      {
        ActPly = 4;

        for (int i = 0; i < 133; i++)
        {
          rem_board[round, i] = board[i];
        }

        round = round + 1;

      }
      // check if there is a move left
      NoMove(ActPly);
    }

    private void NoMove(int ply)
    {
      bool noMove = true;

      for (int i = 22; i < 111; i++)
      { // there is a move possible
        if (noMove == false)
          break;

        if (board[i] == ply)
        { // if this is a player field
          for (int j = 0; j < 6; j++)
          { // check double fields are empty
            if (board[i + MoveDouble[j]] == 1)
            {
              noMove = false;
              break;
            }
          }
          for (int j = 0; j < 12; j++)
          { // check jump fields are empty
            if (board[i + MoveJump[j]] == 1)
            {
              noMove = false;
              break;
            }
          }
        }

      }

      if (noMove == true)
      {  // Player can not move fill rest with other player

        ActPly = 0; // Game over

        int next = ply + 2;
        if (next > 6) next = 4;

        for (int i = 22; i < 111; i++)
        {
          if (board[i] == 1)
            board[i] = next;

        }
      }

      Count();
      UpdateBoard();

      // set message for game over
      string msg = "";
      if ((ActPly == 0) && (cntPly1 > cntPly2))
      {
        msg = "Player 1 wins the game !";
      }
      if ((ActPly == 0) && (cntPly1 < cntPly2))
      {
        msg = "Player 2 wins the game !";
      }
      if ((ActPly == 0) && (cntPly1 == cntPly2))
      {
        msg = "It is a tie !";
      }
      // if game over
      if (msg != "")
      {
        GUIDialogOK dlg = (GUIDialogOK)GUIWindowManager.GetWindow((int)GUIWindow.Window.WINDOW_DIALOG_OK);
        dlg.SetHeading(msg);
        dlg.SetLine(1, msg);
        dlg.SetLine(2, "Result");
        dlg.SetLine(3, cntPly1.ToString() + " : " + cntPly2.ToString());
        dlg.DoModal(GUIWindowManager.ActiveWindow);
      }
    }

    private void CompSelect()
    {
      // search the best move
      double[] thisBest = { 0, 0, 0, 0 };
      double[] bestMove = { 0, 0, 0, 0 };

      // check all fields
      for (int i = 22; i < 111; i++)
      {
        int compHexx = 0;

        // if field is computer
        if (board[i] == computer)
          compHexx = i;

        if (compHexx != 0)
        {
          // Find the best move from every best move
          thisBest = findBestMove(compHexx);

          if (thisBest[0] > bestMove[0])
          {
            bestMove = thisBest;
          } // Find best move if equal ranking
          else if (thisBest[0] == bestMove[0])
          {
            if (thisBest[3] < bestMove[3])
            {
              bestMove = thisBest;
            }
          }
        }
      }

      if (bestMove[2] != 0)
      {
        Select(computer, Convert.ToInt16(bestMove[1]));
        Move(computer, Convert.ToInt16(bestMove[2]));
      }

    }

    private double[] findBestMove(int compHexx)
    {
      double highestRanking = 0;
      int hexxCheck = 0;
      int hexxDest = 0;
      int tryDest = 0;
      double eqCount = 0;

      Random randObj = new Random();

      double[] returnArr = { 0, 0, 0, 0 };

      // calculate the value for selcted pos

      for (int check = 0; check < 3; check++)
      {
        for (int j = 0; j < 6; j++)
        {
          double attackCount = 0;

          if (check == 0)
          {
            // normal double
            hexxCheck = MoveDouble[j];

            double RND = Math.Round(randObj.NextDouble() * 1.5);
            if (RND == 1)
            {
              attackCount = 0.5;
            }
            else
            {
              attackCount = 1.5;
            }
          }
          if (check == 1)
          {
            // jump part 1
            hexxCheck = MoveJump[j];
          }
          if (check == 2)
          {
            // jump part 2
            hexxCheck = MoveJump[j + 6];
          }

          for (int k = 0; k < 6; k++)
          {
            tryDest = compHexx + hexxCheck;
            if (board[tryDest] == 1)
            {
              // If destination is not occupied...
              if (board[tryDest + MoveDouble[k]] == player)
              {
                // Count attacks for each move
                attackCount++;
              }
              if (board[tryDest + MoveDouble[k]] == 1)
              {
                // Count attacks for each move
                attackCount = attackCount + 0.1;
              }
            }
          }
          if (attackCount >= highestRanking)
          {
            // Find the best available attacking move
            if (board[tryDest] == 1)
            {
              highestRanking = attackCount;
              hexxDest = tryDest;
            }
          }
          // Find the better of two equally ranked moves
          if (attackCount == highestRanking)
          {
            eqCount = 0;
            for (int k = 0; k < 6; k++)
            {
              if (board[compHexx + MoveDouble[k]] == computer)
              {
                // Only move if least of your kind surrounding you
                eqCount++;
              }
              else
              {
                eqCount--;
              }
            }
          }
        }
      }

      // return values

      returnArr[0] = highestRanking;
      returnArr[1] = Convert.ToDouble(compHexx);
      returnArr[2] = Convert.ToDouble(hexxDest);
      returnArr[3] = eqCount;
      return returnArr;
    }

    private void Count()
    {
      // set counter to 0
      cntPly1 = 0;
      cntPly2 = 0;
      //count all fields
      for (int j = 22; j < 111; j++)
      {
        if (board[j] == 4 || board[j] == 5)
          cntPly1 = cntPly1 + 1;
        if (board[j] == 6 || board[j] == 7)
          cntPly2 = cntPly2 + 1;
      }
    }

    private void ResetBoard()
    {
      for (int i = 22; i <= 26; i++)
      {
        board[i] = 1;
        GUIControl.EnableControl(GetID, i);
      }
      for (int i = 32; i <= 37; i++)
      {
        board[i] = 1;
        GUIControl.EnableControl(GetID, i);
      }
      for (int i = 42; i <= 48; i++)
      {
        board[i] = 1;
        GUIControl.EnableControl(GetID, i);
      }
      for (int i = 52; i <= 59; i++)
      {
        board[i] = 1;
        GUIControl.EnableControl(GetID, i);
      }
      for (int i = 62; i <= 70; i++)
      {
        board[i] = 1;
        GUIControl.EnableControl(GetID, i);
      }
      for (int i = 73; i <= 80; i++)
      {
        board[i] = 1;
        GUIControl.EnableControl(GetID, i);
      }
      for (int i = 84; i <= 90; i++)
      {
        board[i] = 1;
        GUIControl.EnableControl(GetID, i);
      }
      for (int i = 95; i <= 100; i++)
      {
        board[i] = 1;
        GUIControl.EnableControl(GetID, i);
      }
      for (int i = 106; i <= 110; i++)
      {
        board[i] = 1;
        GUIControl.EnableControl(GetID, i);
      }
    }

    private void SetLevel()
    {
      GetControl(98).SetNavigation(97, 99, 88, 108);
      GetControl(64).SetNavigation(63, 65, 54, 74);

      switch (boardNo)
      {
        case 1:
          GUIControl.DisableControl(GetID, 56);
          GUIControl.DisableControl(GetID, 65);
          GUIControl.DisableControl(GetID, 77);
          board[56] = 10;
          board[65] = 10;
          board[77] = 10;
          break;
        case 2:
          break;
        case 3:
          GetControl(98).SetNavigation(97, 99, 88, 98);
          GUIControl.DisableControl(GetID, 24);
          GUIControl.DisableControl(GetID, 66);
          GUIControl.DisableControl(GetID, 108);
          GUIControl.DisableControl(GetID, 44);
          GUIControl.DisableControl(GetID, 64);
          GUIControl.DisableControl(GetID, 86);
          GUIControl.DisableControl(GetID, 46);
          GUIControl.DisableControl(GetID, 68);
          GUIControl.DisableControl(GetID, 88);
          board[24] = 10;
          board[66] = 10;
          board[108] = 10;
          board[44] = 10;
          board[64] = 10;
          board[86] = 10;
          board[46] = 10;
          board[68] = 10;
          board[88] = 10;
          break;
        case 4:
          GetControl(64).SetNavigation(64, 65, 54, 74);
          GUIControl.DisableControl(GetID, 62);
          GUIControl.DisableControl(GetID, 43);
          GUIControl.DisableControl(GetID, 63);
          GUIControl.DisableControl(GetID, 85);
          GUIControl.DisableControl(GetID, 105);
          GUIControl.DisableControl(GetID, 34);
          GUIControl.DisableControl(GetID, 55);
          GUIControl.DisableControl(GetID, 76);
          GUIControl.DisableControl(GetID, 97);
          GUIControl.DisableControl(GetID, 56);
          GUIControl.DisableControl(GetID, 67);
          GUIControl.DisableControl(GetID, 77);
          GUIControl.DisableControl(GetID, 36);
          GUIControl.DisableControl(GetID, 58);
          GUIControl.DisableControl(GetID, 79);
          GUIControl.DisableControl(GetID, 99);
          GUIControl.DisableControl(GetID, 70);
          board[62] = 10;
          board[43] = 10;
          board[63] = 10;
          board[85] = 10;
          board[105] = 10;
          board[34] = 10;
          board[55] = 10;
          board[76] = 10;
          board[97] = 10;
          board[56] = 10;
          board[67] = 10;
          board[77] = 10;
          board[36] = 10;
          board[58] = 10;
          board[79] = 10;
          board[99] = 10;
          board[70] = 10;
          break;
        case 5:
          GUIControl.DisableControl(GetID, 44);
          GUIControl.DisableControl(GetID, 45);
          GUIControl.DisableControl(GetID, 46);

          GUIControl.DisableControl(GetID, 86);
          GUIControl.DisableControl(GetID, 87);
          GUIControl.DisableControl(GetID, 88);

          GUIControl.DisableControl(GetID, 54);
          GUIControl.DisableControl(GetID, 64);
          GUIControl.DisableControl(GetID, 75);

          GUIControl.DisableControl(GetID, 57);
          GUIControl.DisableControl(GetID, 68);
          GUIControl.DisableControl(GetID, 78);
          board[44] = 10;
          board[45] = 10;
          board[46] = 10;
          board[86] = 10;
          board[87] = 10;
          board[88] = 10;

          board[54] = 10;
          board[64] = 10;
          board[75] = 10;

          board[57] = 10;
          board[68] = 10;
          board[78] = 10;
          break;
      }
    }

    private void SetStones()
    {
      switch (boardNo)
      {
        case 1:
          board[22] = 4;
          board[70] = 4;
          board[106] = 4;
          board[26] = 6;
          board[62] = 6;
          board[110] = 6;
          break;
        case 2:
          board[22] = 4;
          board[70] = 4;
          board[106] = 4;
          board[26] = 6;
          board[62] = 6;
          board[110] = 6;
          break;
        case 3:
          board[65] = 4;
          board[67] = 4;
          board[55] = 4;
          board[56] = 4;
          board[76] = 4;
          board[77] = 4;

          board[22] = 6;
          board[62] = 6;
          board[106] = 6;
          board[26] = 6;
          board[70] = 6;
          board[110] = 6;
          break;
        case 4:
          board[22] = 4;
          board[26] = 6;
          break;
        case 5:
          board[24] = 4;
          board[108] = 6;

          board[62] = 6;
          board[70] = 4;
          break;
      }
    }

    private void SetNavigation()
    {
      for (int j = 0; j < 9; j++)
      {
        for (int i = 0; i < DrawCnt[j]; i++)
        {

          int Nr = Draw[j] + i;

          //default navigation
          int up = Nr - 1;
          int dn = Nr + 1;
          int le = Nr - 10;
          int ri = Nr + 10;

          //make it easier to navigate
          if (j == 0 || j == 2 || j == 4 || j == 6 || j == 8)
          {
            le = Nr - 11;
            ri = Nr + 11;
          }
          //block to top
          if (i == 0)
            up = Nr;
          //block to bottom
          if (i == (DrawCnt[j] - 1))
            dn = Nr;
          //goto to start on left side
          if (j == 0)
            le = 2;
          //block to right
          if (j == 8)
            ri = Nr;
          // some exeption top row
          if (i == 0)
          {
            if (j == 2 || j == 4)
            {
              le = Nr - 10;
            }
            if (j == 5 || j == 7)
            {
              ri = Nr + 11;
            }
          }
          // some exeption bottom row
          if ((i == 5 && j == 1) || (i == 7 && j == 3))
            le = Nr - 11;
          if ((i == 8 && j == 4) || (i == 6 && j == 6))
            ri = Nr + 10;

          //SetNavigation(U, D, L, R)                   
          GUIControl nav = GetControl(Nr);
          if (nav == null) { MediaPortal.GUI.Library.Log.Info("MyHexx: nav control {0} missing", Nr); }
          else { nav.SetNavigation(up, dn, le, ri); }

        }
      }
    }
  }
}