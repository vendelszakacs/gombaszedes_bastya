using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace GombaszedesBastya
{
	public partial class MainWindow : Window
	{
		private const int BoardSize = 8;
		private readonly Random _rand = new Random();

		private Point _rookPos;

		private readonly List<Point> _mushrooms = new List<Point>();

		private int _nextIndex;

		public MainWindow()
		{
			InitializeComponent();
			InitBoardGrid();
			StartNewGame();
		}

		private void InitBoardGrid()
		{
			BoardGrid.RowDefinitions.Clear();
			BoardGrid.ColumnDefinitions.Clear();
			for (int i = 0; i < BoardSize; i++)
			{
				BoardGrid.RowDefinitions.Add(new RowDefinition());
				BoardGrid.ColumnDefinitions.Add(new ColumnDefinition());
			}

			BoardGrid.Children.Clear();

			for (int row = 0; row < BoardSize; row++)
			{
				for (int col = 0; col < BoardSize; col++)
				{
					var border = new Border
					{
						Background = (row + col) % 2 == 0
							? Brushes.Beige
							: Brushes.SaddleBrown,
						BorderBrush = Brushes.Black,
						BorderThickness = new Thickness(0.5),
						Tag = new Point(col, row)
					};

					border.MouseLeftButtonDown += Cell_MouseLeftButtonDown;

					Grid.SetRow(border, row);
					Grid.SetColumn(border, col);
					BoardGrid.Children.Add(border);
				}
			}
		}

		private void StartNewGame()
		{
			_rookPos = new Point(0, BoardSize - 1);

			_mushrooms.Clear();
			_nextIndex = 0;
			StatusText.Text = "Kattints a gombákra a helyes sorrendben!";
			FeedbackImage.Source = null;

			GenerateMushroomsForRook();
			RedrawBoard();
		}

		private void GenerateMushroomsForRook()
		{
			Point prev = _rookPos;

			while (_mushrooms.Count < 5)
			{
				bool sameRow = _rand.Next(2) == 0;

				int newCol = (int)prev.X;
				int newRow = (int)prev.Y;

				if (sameRow)
				{
					newCol = _rand.Next(BoardSize);
				}
				else
				{
					newRow = _rand.Next(BoardSize);
				}

				Point candidate = new Point(newCol, newRow);

				if (candidate == prev) continue;
				if (_mushrooms.Contains(candidate)) continue;

				_mushrooms.Add(candidate);
				prev = candidate;
			}
		}

		private void RedrawBoard()
		{
			foreach (UIElement child in BoardGrid.Children)
			{
				if (child is Border border)
				{
					border.Child = null;

					Point pos = (Point)border.Tag;
					int col = (int)pos.X;
					int row = (int)pos.Y;

					// gombák
					int index = _mushrooms.IndexOf(pos);
					if (index >= 0)
					{
						var mushroomImage = CreateImage("pack://application:,,,/Images/mushroom.png");

						var grid = new Grid();
						grid.Children.Add(mushroomImage);

						var text = new TextBlock
						{
							Text = (index + 1).ToString(),
							Foreground = Brushes.Red,
							FontWeight = FontWeights.Bold,
							HorizontalAlignment = HorizontalAlignment.Right,
							VerticalAlignment = VerticalAlignment.Top,
							Margin = new Thickness(2)
						};
						grid.Children.Add(text);

						border.Child = grid;
					}

					// bástya
					if (col == (int)_rookPos.X && row == (int)_rookPos.Y)
					{
						var rookImage = CreateImage("pack://application:,,,/Images/rook.png");
						border.Child = rookImage;
					}
				}
			}
		}

		private Image CreateImage(string uri)
		{
			return new Image
			{
				Source = new BitmapImage(new Uri(uri)),
				Stretch = Stretch.Uniform
			};
		}

		private void Cell_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
		{
			if (sender is not Border border) return;
			Point clickedPos = (Point)border.Tag;

			int mushroomIndex = _mushrooms.IndexOf(clickedPos);
			if (mushroomIndex == -1)
			{
				ShowSad();
				return;
			}

			if (mushroomIndex != _nextIndex)
			{
				ShowSad();
				return;
			}

			if (!IsRookMoveLegal(_rookPos, clickedPos))
			{
				ShowSad();
				return;
			}

			_rookPos = clickedPos;
			_nextIndex++;
			ShowSmile();

			if (_nextIndex >= _mushrooms.Count)
			{
				StatusText.Text = "Gratulálok, minden gombát összegyűjtöttél!";
			}

			RedrawBoard();
		}

		private bool IsRookMoveLegal(Point from, Point to)
		{
			// bástya: azonos sor VAGY azonos oszlop
			return from.X == to.X || from.Y == to.Y;
		}

		private void ShowSmile()
		{
			FeedbackImage.Source = new BitmapImage(
				new Uri("pack://application:,,,/Images/smile.png"));
		}

		private void ShowSad()
		{
			FeedbackImage.Source = new BitmapImage(
				new Uri("pack://application:,,,/Images/sad.png"));
		}

		private void NewGameButton_Click(object sender, RoutedEventArgs e)
		{
			StartNewGame();
		}
	}
}