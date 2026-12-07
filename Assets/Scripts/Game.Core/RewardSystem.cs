namespace Game.Core
{
    /// 던전 러너 — 스테이지 보상 정산 (레거시)
    /// 이 클래스에는 9주차에서 배운 코드 스멜이 의도적으로 심어져 있다.
    /// 10주차: 이 파일을 "고치기 전에" 현재 동작을 테스트로 고정한다(특성화 테스트).
    public class RewardSystem
    {
        public string grade;   // 최근 판정 등급 ("S"/"A"/"B"/"C")
        public int lastR;      // 최근 보상액

        const int CoinValue = 10;
        const int BossValue = 50;
        const float Diff2Rate = 1.2f;
        const float Diff3Rate = 1.5f;
        const float EventRate = 1.5f;
        const int SGradeBonus = 100;
        const int SGradeTime = 60;
        const int AGradeTime = 90;
        const int BGradeTime = 120;

        // t: 클리어 시간(초), c: 코인 수, b: 보스 처치 수, diff: 난이도(1~3), isEvent: 이벤트 기간 여부
        public int ApplyStageReward(int t, int c, int b, bool isEvent, int diff)
        {
            int r = CalcBaseReward(c, b, isEvent, diff);
            grade = JudgeGrade(t);
            if (grade == "S") r += SGradeBonus;

            lastR = r;
            return r;
        }

        int CalcBaseReward(int c, int b, bool isEvent, int diff)
        {
            int r = c * CoinValue + b * BossValue;
            if (diff == 2) r = (int)(r * Diff2Rate);
            if (diff == 3) r = (int)(r * Diff3Rate);
            if (isEvent) r = (int)(r * EventRate);
            return r;
        }

        string JudgeGrade(int t)
        {
            if (t < SGradeTime) return "S";
            if (t < AGradeTime) return "A";
            if (t < BGradeTime) return "B";
            return "C";
        }
    }
}
