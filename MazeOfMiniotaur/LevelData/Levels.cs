using System.Numerics;

namespace MazeOfMiniotaur.LevelData
{
    public class Levels
    {
        public List<LevelSettings> LevelSettingsList => GenerateLevels();

        private List<LevelSettings> GenerateLevels()
        {
            var levels = new List<LevelSettings>
            {
                new LevelSettings {
                    LevelName = "Entering the Maze",
                    map = @"
#################
#C #       M   ##
#M#        #    #
#   #      #   T#
#           #####
#     #     M   #
#    #   #  ##  #
###M##   #      #
#     # S #     #
#################",
                    EnemyLevel = 1,
                    LevelIndex = 0

                },
                new LevelSettings {
                    LevelName = "Hallway",
                    map = @"
########################
#C #              M   ##
#M#               #    #
#   #             #   T#
#                  #####
#     #            M   #
#S   #   #         ##  #
###M##   #             #
#     #   #            #
########################",
                    EnemyLevel = 2,
                    LevelIndex = 1
                    },
                new LevelSettings {
                    LevelName = "The Lair",
                    map = @"
########################
#C #              M   ##
#M#               #    #
#   #             #   T#
#                  #####
#     #            M   #
#S   #   #         ##  #
###M##   #             #
#     #   #            #
########################",
                    EnemyLevel = 3,
                    LevelIndex = 2
                }
            };
            return levels;
        }
    }
}
