using Godot;
#nullable enable
public partial class Game : Node2D
{
	private Label? _scoreLeft, _scoreRight;
	private Ball? _ball;
	private VertWall? _left, _right;
	private int _p1Score = 0, _p2Score = 0;

	public override void _Ready()
	{
		_scoreLeft = GetNode<Label>("UI/labelScoreLeft");
		_scoreRight = GetNode<Label>("UI/labelScoreRight");
		_ball = GetNode<Ball>("ball");

		_left = GetNode<VertWall>("walls/left");
		_right = GetNode<VertWall>("walls/right");
		
		_left.OnScore += OnScore;
		_right.OnScore += OnScore;

		UpdateUI();
	}

	private void OnScore(int scoringPlayer)
	{
		if (scoringPlayer == 1) _p1Score++;
		else _p2Score++;
		UpdateUI();
		_ball?.Reset();
	}

	private void UpdateUI()
	{
		_scoreLeft!.Text = _p1Score.ToString();
		_scoreRight!.Text = _p2Score.ToString();
	}

	public override void _ExitTree()
	{
		_left!.OnScore -= OnScore;
		_right!.OnScore -= OnScore;
	}

}
