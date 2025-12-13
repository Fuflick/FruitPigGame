using System;

public interface IGameTimer
{
	float GetRemainingTime();
	event Action OnTimeUp;
}
