using System;

namespace CZU_AUTOMAT
{
    public class MotivManager
    {

        public bool PurchaseMotiv(GameState gameState, int motivIndex, int cost)
        {
           
            if (gameState.CanAfford(cost))
            {
                gameState.SpendKredity(cost);

                gameState.UnlockedMotivy[motivIndex] = 1;
                gameState.Buff += 0.05;
                return true;
            }
            return false;
        }

        public bool UnlockTitle(GameState gameState, string titleType, int cost)
        {
            switch (titleType) // bc, ing, phd
            {
                case "Bc":
                    if (!gameState.Bc && gameState.CanAfford(cost)) // if bc false and can spend kredit
                    {

                        gameState.Bc = true;
                        gameState.Buff += 0.20;
                        gameState.SpendKredity(cost);
                        
                        return true;
                    }
                    break;

                case "Ing":
                    if (!gameState.Ing && gameState.CanAfford(cost))
                    {
                        gameState.Ing = true;
                        gameState.Buff += 0.30;
                        gameState.SpendKredity(cost);
                        return true;
                    }
                    break;

                case "Phd":
                    if (!gameState.Phd && gameState.CanAfford(cost))
                    {
                        gameState.Phd = true;
                        gameState.Buff += 0.50;
                        gameState.SpendKredity(cost);
                        return true;
                    }
                    break;
            }

            return false;
        }

       
    }
}