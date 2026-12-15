public class Twitter {

    public Dictionary<int, List<(int time, int tweetId)>> NewsFeed = 
                            new Dictionary<int, List<(int time, int tweetId)>>();
    public Dictionary<int, List<int>> FollowerList = new Dictionary<int, List<int>>();
    private int _time=0;

    public Twitter() {

    }
    
    public void PostTweet(int userId, int tweetId) {
        if (NewsFeed.ContainsKey(userId)){
            NewsFeed[userId].Add((_time++,tweetId));
        }
        else{
            NewsFeed[userId]=new List<(int time, int tweetId)> { (_time++,tweetId) };
        }    
    }
    public IList<int> GetNewsFeed(int userId) {
        List<int> _result= new List<int>{}; 
        List<(int time, int tweetId)> combined = new List<(int time, int tweetId)>{};
        if(NewsFeed.ContainsKey(userId)) {
            foreach((int time, int tweetId) in NewsFeed[userId]) {
                combined.Add((time,tweetId));
            }
        }
        if (FollowerList.ContainsKey(userId)){
            foreach(int followeeId in FollowerList[userId]) {
                if (NewsFeed.ContainsKey(followeeId)){
                    combined.AddRange(NewsFeed[followeeId]); 
                }
            }  
        } 
        combined.Sort((a,b)=> b.time.CompareTo(a.time));
        int x= Math.Min(10,combined.Count);
        for (int i=0;i<x;i++){
            _result.Add(combined[i].tweetId);
        }
        return _result;

    }
        
        
       //earlier had to check if all code paths returned a value, but now simplified it to not use an if-else, so it just returns a [] when no posts are posted by UserId
    
    public void Follow(int followerId, int followeeId) {
        //check if user follows themself
        if (followerId!=followeeId) {
            if (FollowerList.ContainsKey(followerId)) {
                if (!FollowerList[followerId].Contains(followeeId)) {
                    FollowerList[followerId].Add(followeeId);
                }
            }
            else{
                FollowerList[followerId] = new List<int>{followeeId};
            }
        }        
    }
    
    public void Unfollow(int followerId, int followeeId) {
        if (followerId!=followeeId) {
            if (FollowerList.ContainsKey(followerId)) {
                if (FollowerList[followerId].Contains(followeeId)){
                    FollowerList[followerId].Remove(followeeId);
                }
            }
        }
        
    }
}

/**
 * Your Twitter object will be instantiated and called as such:
 * Twitter obj = new Twitter();
 * obj.PostTweet(userId,tweetId);
 * IList<int> param_2 = obj.GetNewsFeed(userId);
 * obj.Follow(followerId,followeeId);
 * obj.Unfollow(followerId,followeeId);
 */