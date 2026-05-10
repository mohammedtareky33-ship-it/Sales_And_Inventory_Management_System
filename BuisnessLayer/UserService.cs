using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;
using SharedLayer;
namespace BuisnessLayer
{
    public  class UserService
    {
        UserDataAccess _UserDataAccess = new UserDataAccess();
        bool isValidToAdd(UserAddDTO user)
        {
            if (string.IsNullOrEmpty(user.UserName)||user.UserName.Length<3||string.IsNullOrEmpty(user.Password)||user.Password.Length<4)
            { return false; }
            return true;
        }
        bool isValidNewPassword(string pass)
        {
            return pass!=null && pass.Length>3;
        }
        public async Task<int> Add(UserAddDTO user,int permission)
        {
            
                if (!Permissions.HasPermission(permission, Permissions.enPermissions.Users))
                    throw new UnauthorizedAccessException("this user can't Add users");
            if (!isValidToAdd(user))
                throw new Exception("Username must be above 2 chars and password above 3 chars");
                user= new UserAddDTO(user.UserName, Utilies.getHashedString(user.Password), user.CreatedByUserId, user.Permissions);

                return await _UserDataAccess.Add(user);
          
          
        }
        public async Task<UserReadDTO> getUser(int userId, int permission)
        {

            if (!Permissions.HasPermission(permission, Permissions.enPermissions.Users))
                throw new UnauthorizedAccessException("this user can't show users");
            return await _UserDataAccess.getUser(userId);
        }
        public async Task<UserReadDTO> getUser(string userName, int permission)
        {
            if (!Permissions.HasPermission(permission, Permissions.enPermissions.Users))
                throw new UnauthorizedAccessException("this user can't show users");
            return await _UserDataAccess.getUser(userName);
        }
        public  async Task<int> getPagesNum(int pageSize,int permission)
        {
            if (!Permissions.HasPermission(permission, Permissions.enPermissions.Users))
                throw new UnauthorizedAccessException("this user can't show users");
            return await _UserDataAccess.getPagesNum(pageSize);
        }
        public async  Task<(List<UserReadDTO>users, int usersCount)> getUserList(int pageNum,int pageSize,int permission)
        {
            if (!Permissions.HasPermission(permission, Permissions.enPermissions.Users))
                throw new UnauthorizedAccessException("this user can't show users");
            return await _UserDataAccess.getUsersList(pageNum,pageSize);
        }
        public async Task<UserReadDTO> getUserForLogin(string userName, string password)
        {
            password = Utilies.getHashedString(password);
            return await _UserDataAccess.getUserByUserNameAndPassword(userName,password);
        }
        public async Task<bool> UpdatePassword(UserUpdatePasswordDTO user,string prevPassword)
        {
            try
            {
       if(!isValidNewPassword(user.Password))
                    throw new Exception("the new Password must be above or equal 4 chars");

                prevPassword=Utilies.getHashedString(prevPassword);
                    bool isCorrectPrevPassword =await _UserDataAccess.isPasswordCorrectForUserId(user.UserId,prevPassword);
                    if (!isCorrectPrevPassword)
                        throw new Exception("the prev Password isnt correct");

                    return await _UserDataAccess.UpdatePassword(new UserUpdatePasswordDTO(user.UserId, Utilies.getHashedString(user.Password)));

            }
            catch (Exception e) {
                throw;
            }

        }
        public  async Task<bool> UpdatePermissions(UserUpdatePermissionDTO user,int CurrentUserPermission)
        {
            if (!Permissions.HasPermission(CurrentUserPermission, Permissions.enPermissions.Users))
                throw new UnauthorizedAccessException("this user can't Update users");
            return await _UserDataAccess.UpdatePermissions(user, CurrentUserPermission);
        }
            public  async Task<bool> Delete(int UserId)
        {

            return await _UserDataAccess.Delete(UserId);
        }

    }
}
