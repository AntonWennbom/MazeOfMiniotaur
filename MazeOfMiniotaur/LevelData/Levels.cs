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
#C #      M    ##
#M#       #   ###
#   #      #  MT#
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
##################################
#        M           M          ##
#   #####################        #
#   #C   #          M       #    #
##  ##   M  #       #        #####
#    M########      #        M   #
#S   #   #    #     #        ##  #
######   M     ##############    #
#T       #                       #
##################################",
                    EnemyLevel = 2,
                    LevelIndex = 1
                    },
                new LevelSettings {
                    LevelName = "The Lair",
                    map = @"
###################################################
#S #   #        #  M  #  M      ##                #
#M#       #   #   ##  #  #      #  # # #          #
#  #  # ############  #  #   M   #     #          #
#  #    #C  M            #        ###  # #######  #
#  #   ###################      #   #MM# #C ####  #
#  # T #       M       M  #            # #     M  #
#   ####  ############### ############## ######## #
#                                                 #
###################################################",
                    EnemyLevel = 3,
                    LevelIndex = 2
                },
                 new LevelSettings {
                    LevelName = "The Hall of the Minotaur",
                    map = @"
###################################################
####    #    #   #   #C  #   #   #    #    #  #####
# S                                            M T#
####    #C   #   #   #   #   #   #C   #    #  #####
###################################################",
                    EnemyLevel = 4,
                    LevelIndex = 3
                }
            };
            return levels;
        }
    }
}
