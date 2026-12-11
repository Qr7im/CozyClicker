using System;
using System.Collections.Generic;
using PlayerProgression;
using Zenject;

namespace Leaderboards
{
    /// <summary>
    /// Offline local leaderboard (Android build).
    /// Replaces the Yandex leaderboard: shows the local player with their
    /// current level. No account or internet connection is involved.
    /// </summary>
    public class LeaderboardService : ILeaderboardService, IInitializable, IDisposable
    {
        private LeaderboardConfig _config;
        private IPlayerProgressionService _progression;
        private LeaderboardViewData _data = new LeaderboardViewData();
        private int _submittedScore;

        public bool IsAuthorized => true;
        public bool IsLoading => false;
        public LeaderboardViewData Data => _data;
        public int SubmittedScore => _submittedScore;

        public event Action<LeaderboardViewData> DataReceived;
        public event Action Changed;

        [Inject]
        public void Construct(LeaderboardConfig config, IPlayerProgressionService progression)
        {
            _config = config;
            _progression = progression;
        }

        public void Initialize()
        {
            _progression.LevelCompleted += OnLevelCompleted;
            Refresh();
        }

        public void Dispose()
        {
            _progression.LevelCompleted -= OnLevelCompleted;
        }

        public void SubmitCurrentLevel()
        {
            SubmitScore(_progression.CurrentLevel);
        }

        public void SubmitScore(int score)
        {
            if (score > _submittedScore)
            {
                _submittedScore = score;
            }
            Refresh();
        }

        public void RequestData()
        {
            Refresh();
            DataReceived?.Invoke(_data);
        }

        public void RequestAuth()
        {
            // Offline build: no authorization needed.
            Refresh();
        }

        private void OnLevelCompleted(int completedLevels)
        {
            if (_config == null || _config.SubmitOnLevelUp)
            {
                SubmitCurrentLevel();
            }
        }

        private void Refresh()
        {
            int level = _progression != null ? _progression.CurrentLevel : 0;
            _data = new LeaderboardViewData
            {
                Entries = new List<LeaderboardEntryViewData>
                {
                    new LeaderboardEntryViewData
                    {
                        Rank = 1,
                        Name = "أنت",
                        Score = level,
                        IsCurrentPlayer = true
                    }
                },
                CurrentPlayerRank = 1,
                CurrentPlayerScore = level,
                HasData = true,
                IsLoading = false,
                IsAuthorized = true
            };
            Changed?.Invoke();
        }
    }
}
