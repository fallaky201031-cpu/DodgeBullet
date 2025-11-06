using UnityEngine;
using UnityEngine.SceneManagement; // 씬 전환을 위해 필요

public class StartSceneManager : MonoBehaviour
{
    [Tooltip("게임이 시작될 다음 씬의 이름")]
    public string gameSceneName = "SampleScene"; // 유니티 에디터에서 "SampleScene"으로 설정해주세요.

    // 시작 버튼을 클릭했을 때 호출될 함수
    public void OnStartButtonClick()
    {
        Debug.Log("게임 시작 버튼 클릭!");
        Time.timeScale = 1f; // 게임 오버 후 재시작 시 Time.timeScale이 0일 수 있으므로 1로 설정
        SceneManager.LoadScene(gameSceneName);
    }

    // Update 함수는 매 프레임마다 호출됩니다.
    private void Update()
    {
        // 'Enter' 키 (키보드 Return) 또는 'Keypad Enter' (숫자 패드 Enter)가
        // 눌렸는지 확인합니다.
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            // Enter 키가 눌렸다면, 시작 버튼을 클릭한 것과
            // 동일한 함수(OnStartButtonClick)를 호출합니다.
            OnStartButtonClick();
        }
    }
}