using SelimYasinUzun.DTO.Concrete;

namespace SelimYasinUzun.Core.Abstract
{
    public interface IMessageService
    {
        List<MessageListDto> GetAll();
        MessageListDto? GetById(int id);
        int GetUnreadCount();
        void Add(MessageCreateDto dto);
        void MarkAsRead(int id);
        void Delete(int id);
    }
}
