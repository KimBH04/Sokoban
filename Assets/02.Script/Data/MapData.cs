using UnityEngine;

[CreateAssetMenu(fileName = "NewMap", menuName = "World/Map")]
public class MapData : ScriptableObject
{
    [field: SerializeField] public int Row { get; private set; }
    [field: SerializeField] public int Column { get; private set; }
    [field: SerializeField] public Vector2Int PlayerPosition { get; private set; }

    [field: SerializeField, TextArea(50, 100)] public string Map { get; private set; }
    
    /**
        <see cref="Map"/> 작성 규칙
        - 줄의 길이는 <see cref="Row"/>, 한 줄은 <see cref="Column"/>에 맞춰서 문자열을 작성하세요.
        - <see cref="PlayerPosition"/>의 x은 Row보다 작고 y는 Column보다 작은 음이아닌 정수를 입력하세요.
        - <see cref="Property"/>에 'A'의 아스키 값을 더한 char 형태로 작성하세요.
        - 값은 <see cref="Property.Wall"/>, <see cref="Property.Box"/>, <see cref="Property.Goal"/>만 사용하세요.
        - 해결할 수 없는 맵은 작성하지 마세요.
    */
}
