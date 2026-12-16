using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using Godot.Collections;
using Action = Iternia.Scripts.Models.Action;

namespace Iternia.Scripts.Core;

public class TileMask
{
    public readonly HashSet<GridPos> Positions;

    private TileMask(IEnumerable<GridPos> positions)
    {
        Positions = new HashSet<GridPos>(positions);
    }

    public static TileMask Parse(string mask)
    {
        var positions = new List<GridPos>();
        var rows = mask.Split('/', StringSplitOptions.RemoveEmptyEntries);
        
        if (rows.Length != 3)
            throw new ArgumentException("TileMask string must have exactly 3 rows separated by '/'.", nameof(mask));

        for (int collum = 0; collum < 3; collum++)
        {
            if (rows[collum].Length != 3) 
                throw new ArgumentException("Each row in TileMask string must have exactly 3 characters.", nameof(mask));

            for (int rank = 0; rank < 3; rank++)
            {
                if (rows[collum][rank] != '.')
                {
                    positions.Add(new GridPos(rank, collum));
                }
            }
        }
        
        return new TileMask(positions);
    }
    
    public static TileMask Parse(Basis mask)
    {
        List<GridPos> positions = [];
        if (mask.Column0.X != 0) positions.Add(new GridPos(0,0));
        if (mask.Column1.X != 0) positions.Add(new GridPos(1,0));
        if (mask.Column2.X != 0) positions.Add(new GridPos(2,0));
        if (mask.Column0.Y != 0) positions.Add(new GridPos(0,1));
        if (mask.Column1.Y != 0) positions.Add(new GridPos(1,1));
        if (mask.Column2.Y != 0) positions.Add(new GridPos(2,1));
        if (mask.Column0.Z != 0) positions.Add(new GridPos(0,2));
        if (mask.Column1.Z != 0) positions.Add(new GridPos(1,2));
        if (mask.Column2.Z != 0) positions.Add(new GridPos(2,2));
        return new TileMask(positions);
    }

    public static TileMask SquaresToHit(TileMask aoi, GridPos originPoint)
    {
        List<GridPos> posList = [];
        for (int collum = -1; collum < 2; collum++)
        {
            for (int row = -1; row < 2; row++)
            {
                if (originPoint.collum + collum >= 0 && originPoint.collum + collum < 3
                    &&
                    originPoint.row + row >= 0 && originPoint.row + row < 3
                    &&
                    aoi.Positions.Contains(new GridPos(collum + 1, row + 1))
                )
                    posList.Add(new GridPos(originPoint.collum + collum, originPoint.row + row));
            }
        }
        return new TileMask(posList);
    }

    public static TileMask AlwaysAbleToAttack(Array<Action> actions)
    {
        TileMask suitableTiles = new([]);
        List<TileMask> whichTilesCanBeTargeted = [];
        foreach (Action action in actions)
        {
            string actionTargetString = action.TargetSquares.ToString();
            if (!actionTargetString.Contains('.') && action.TargetSide == TargetSide.Enemy)
            {
                suitableTiles =  suitableTiles.Add(action.OriginSquares);
            }
            else
            {
                for (int len = 0; len < actionTargetString.Length; len++)
                {
                    if (action.OriginSquares.ToString()[len] == 'X')
                    {
                        if (whichTilesCanBeTargeted.ElementAtOrDefault(len) != null)
                            whichTilesCanBeTargeted[len] =  whichTilesCanBeTargeted[len].Add(action.OriginSquares);
                        else 
                            whichTilesCanBeTargeted.Add(action.OriginSquares);
                    }
                }
            }
        }
        
        for (int count = 0; count < whichTilesCanBeTargeted.Count; count++)
        {
            if (!whichTilesCanBeTargeted[count].ToString().Contains('.'))
            {
                string tempPosToAdd = "";
                for (int count2 = 1; count2 <= whichTilesCanBeTargeted.Count + 1; count2++)
                {
                    if (count2 % 4 == 0) tempPosToAdd += '/';
                    else if (count2 != count) tempPosToAdd += '.';
                    else tempPosToAdd += 'X';
                }
                suitableTiles = suitableTiles.Add(Parse(tempPosToAdd));
            }
        }
        return suitableTiles;
    }

    public TileMask Add(TileMask tilesToAdd)
    {
        string currentPositions = ToString();
        string newPositions = tilesToAdd.ToString();
        string combinedPositions = "";
        for (int len = 0; len < currentPositions.Length; len++)
        {
            switch (currentPositions[len])
            {
                case 'X':
                    combinedPositions += 'X';
                    break;
                case '.':
                    if (newPositions[len] == 'X') combinedPositions += 'X';
                    else combinedPositions += '.';
                    break;
                case '/':
                    combinedPositions += '/';
                    break;
            }
        }
        return Parse(combinedPositions);
    }

    public new string ToString()
    {
        string returnString = "";
        for (int collum = 0; collum < 3; collum++)
        {
            for (int row = 0; row < 3; row++)
            {
                if (Positions.Contains(new GridPos(row, collum))) returnString += "X";
                else returnString += ".";
            }
            returnString += "/";
        }
        return returnString.Remove(11);
    }
}
