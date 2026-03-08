Option Strict On
Option Infer On
Imports VbPixelGameEngine
Imports System.MathF

Public NotInheritable Class FlappyBird
    Inherits PixelGameEngine

    Private Enum GameState As Byte
        Title = 0
        Playing = 1
        Paused = 2
        GameOver = 3
    End Enum

    Private Class PipePair
        Public Property X As Single
        Public Property GapY As Single
        Public Property IsScored As Boolean
    End Class

    Friend Const VIEWPORT_W As Integer = 800, VIEWPORT_H As Integer = 600

    Private birdPos As Vf2d
    Private birdVelocity As Single
    Private pipeSpawnTimer As Single
    Private score As Integer
    Private gState As GameState

    Private Const GRAVITY As Single = 800.0F
    Private Const JUMP_FORCE As Single = -300.0F
    Private Const BIRD_RADIUS As Integer = 10

    Private ReadOnly pipes As New List(Of PipePair)
    Private ReadOnly pipeSpawnInterval As Single = 1.5F
    Private ReadOnly pipeWidth As Integer = 50
    Private ReadOnly pipeGapHeight As Integer = 150
    Private ReadOnly pipeMoveSpeed As Single = 200.0F

    Private ReadOnly bgmMainTheme As New SoundPlayer("Sounds/main_theme.mp3")
    Private ReadOnly sndJumping As New SoundPlayer("Sounds/jumping.wav")
    Private ReadOnly sndScoring As New SoundPlayer("Sounds/scoring.wav")
    Private ReadOnly sndGameOver As New SoundPlayer("Sounds/game_over.wav")

    Public Sub New()
        AppName = "VBPGE Flappy Bird"
    End Sub

    Friend Shared Sub Main()
        With New FlappyBird
            If .Construct(VIEWPORT_W, VIEWPORT_H, fullScreen:=True) Then .Start()
        End With
    End Sub

    ''' <summary>
    ''' Checks whether a circle collides with a rectangle during the game.
    ''' </summary>
    ''' <param name="circlePos">The position of the circle.</param>
    ''' <param name="radius">The radius of the circle.</param>
    ''' <param name="rectPos">The position of the rectangle.</param>
    ''' <param name="rectSize">The size of the rectangle.</param>
    ''' <returns>True is a circle collides with the rectangle; otherwise, False.</returns>
    Private Shared Function CollideCRect _
            (circlePos As Vf2d, radius As Single, rectPos As Vf2d, rectSize As Vf2d) As Boolean
        Dim closestX = Max(rectPos.x, Min(circlePos.x, rectPos.x + rectSize.x))
        Dim closestY = Max(rectPos.y, Min(circlePos.y, rectPos.y + rectSize.y))
        Dim dx As Single = circlePos.x - closestX
        Dim dy As Single = circlePos.y - closestY
        Return (dx * dx + dy * dy) < (radius * radius)
    End Function

    Private Sub ResetGameplayStatus()
        birdPos = New Vf2d(VIEWPORT_W / 4, VIEWPORT_H / 2)
        birdVelocity = 0
        pipeSpawnTimer = 0
        score = 0
    End Sub

    Protected Overrides Function OnUserCreate() As Boolean
        ResetGameplayStatus()
        gState = GameState.Title
        Return True
    End Function

    Protected Overrides Function OnUserUpdate(elapsedTime As Single) As Boolean
        Clear(Presets.DarkCyan)

        If gState = GameState.Playing Then
            ' Handle the player's input.
            If GetKey(Key.SPACE).Pressed Then 
                birdVelocity = JUMP_FORCE
                sndJumping.PlayOnce()
            End If
            If GetKey(Key.P).Pressed Then gState = GameState.Paused

            ' Update physics.
            birdVelocity += GRAVITY * elapsedTime
            birdPos.y += birdVelocity * elapsedTime

            ' Check screen boundaries.
            If birdPos.y < BIRD_RADIUS OrElse birdPos.y > VIEWPORT_H - BIRD_RADIUS Then
                gState = GameState.GameOver
                bgmMainTheme.Stop()
                sndGameOver.PlayOnce()
            End If

            ' Update all pipes by moving them left.
            For Each pipe In pipes : pipe.X -= pipeMoveSpeed * elapsedTime : Next pipe

            ' Remove off-screen pipes.
            pipes.RemoveAll(Function(p) p.X + pipeWidth < 0)

            ' Spawn new pipes.
            pipeSpawnTimer += elapsedTime
            Const LIMIT As Integer = 100
            If pipeSpawnTimer >= pipeSpawnInterval Then
                pipeSpawnTimer = 0
                Dim rawGapY = CSng(pipeGapHeight / 2 + Rnd * (VIEWPORT_H - pipeGapHeight))
                pipes.Add(New PipePair With {
                    .X = VIEWPORT_W,
                    .GapY = Math.Clamp(rawGapY, LIMIT, VIEWPORT_H - LIMIT),
                    .IsScored = False
                })
            End If

            ' Collision detection logic as follows.
            For Each pipe As PipePair In pipes
                ' Top pipe collision.
                Dim topPipeY As Single = pipe.GapY - pipeGapHeight / 2.0F
                Dim topPipeRect As New Vf2d(pipe.X, 0)
                Dim topPipeSize As New Vf2d(pipeWidth, topPipeY)
                If CollideCRect(birdPos, BIRD_RADIUS, topPipeRect, topPipeSize) Then
                    gState = GameState.GameOver
                    bgmMainTheme.Stop()
                    sndGameOver.PlayOnce()
                End If

                ' Bottom pipe collision.
                Dim bottomPipeY As Single = pipe.GapY + pipeGapHeight / 2.0F
                Dim bottomPipeRect As New Vf2d(pipe.X, bottomPipeY)
                Dim bottomPipeSize As New Vf2d(pipeWidth, VIEWPORT_H - bottomPipeY)
                If CollideCRect(birdPos, BIRD_RADIUS, bottomPipeRect, bottomPipeSize) Then
                    gState = GameState.GameOver
                    bgmMainTheme.Stop()
                    sndGameOver.PlayOnce()
                End If
            Next pipe

            ' Update the player's score.
            For Each pipe As PipePair In pipes
                If Not pipe.IsScored AndAlso birdPos.x > pipe.X + pipeWidth Then
                    score += 1
                    sndScoring.PlayOnce()
                    pipe.IsScored = True
                End If
            Next pipe
        ElseIf gState = GameState.GameOver AndAlso GetKey(Key.R).Pressed Then
            ' Restart the game by pressing "R".
            ResetGameplayStatus()
            gState = GameState.Playing
            bgmMainTheme.PlayLooping()
            pipes.Clear()
        End If

        ' Draw the player (i.e. the red bird).
        If gState <> GameState.Title Then FillCircle(birdPos, BIRD_RADIUS, Presets.Red)

        ' Draw green pipes, both top ones and bottom ones.
        For Each pipe As PipePair In pipes
            Dim topPipeY As Single = pipe.GapY - pipeGapHeight / 2.0F
            FillRect(New Vf2d(pipe.X, 0), New Vf2d(pipeWidth, topPipeY), Presets.Green)

            Dim bottomPipeY As Single = pipe.GapY + pipeGapHeight / 2.0F
            FillRect(New Vf2d(pipe.X, bottomPipeY),
                     New Vf2d(pipeWidth, VIEWPORT_H - bottomPipeY),
                     Presets.Green)
        Next pipe

        ' Draw information.
        DrawString(New Vf2d(10, 10), $"score: {score,3}", Presets.Snow, 3)
        DrawString(New Vf2d(VIEWPORT_W \ 2, 10), "SPACE = jump, P = pause", Presets.Snow, 2)

        Const FIRST_LINE_X = VIEWPORT_W \ 2 - 125
        Const FIRST_LINE_Y = VIEWPORT_H \ 2 - 20
        Const SECOND_LINE_Y = VIEWPORT_H \ 2 + 30
        Select Case gState
            Case GameState.GameOver
                DrawString(FIRST_LINE_X, FIRST_LINE_Y, "GAME OVER!", Presets.DarkBlue, 3)
                DrawString(150, SECOND_LINE_Y, "Press ""R"" to restart.", Presets.DarkBlue, 3)
            Case GameState.Title
                DrawString(FIRST_LINE_X, FIRST_LINE_Y, "FLAPPY BIRD", Presets.Apricot, 3)
                DrawString(150, SECOND_LINE_Y, "Press SPACE to begin.", Presets.Apricot, 3)
                If GetKey(Key.SPACE).Pressed Then 
                    gState = GameState.Playing
                    bgmMainTheme.PlayLooping()
                End If
            Case GameState.Paused
                DrawString(FIRST_LINE_X, FIRST_LINE_Y, "GAME PAUSED", Presets.DarkBlue, 3)
                DrawString(150, SECOND_LINE_Y, "Press SPACE to resume.", Presets.DarkBlue, 3)
                If GetKey(Key.SPACE).Pressed Then gState = GameState.Playing
        End Select

        Return Not GetKey(Key.ESCAPE).Pressed
    End Function
End Class