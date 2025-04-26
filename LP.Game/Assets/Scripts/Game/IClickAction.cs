namespace Assets.Scripts {
    public interface IClickAction {
    
        public static readonly IClickAction None = new NoAction();
        class NoAction : IClickAction {
            public void OnClick() {}
        }
        
        public void OnClick();
    }

    public static class ClickActionExtensions {
        public static bool IsNoAction(this IClickAction clickAction) => clickAction.GetType() == typeof(IClickAction.NoAction);
    }
}