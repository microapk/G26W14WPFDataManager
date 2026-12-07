namespace G26W14WPFDataManager;

// 저장소가 비어 있을 때 넣는 초기 데이터
// static class라서 new SampleGundams() 할 수 없음
// 이미지 주소는 비워 두었음. 추가 다이얼로그에서 직접 입력
public static class SampleGundams {
    public static Gundam[] All() => [
        new(0, "건담", "RX-78-2", "연방군", null),
        new(0, "자쿠 II", "MS-06", "지온군", null),
        new(0, "건탱크", "RX-75-4", "연방군", null),
        new(0, "건캐논", "RX-77-2", "연방군", null),
        new(0, "캠퍼", "MS-18E", "지온군", null),
    ];
}
