import { useEffect, useState } from 'react';
import { useNavigate, useParams } from 'react-router-dom';
import {
  Alert, Box, Button, Chip, CircularProgress, FormControlLabel, IconButton,
  Paper, Stack, Switch, TextField, Typography,
} from '@mui/material';
import ArrowBackIcon from '@mui/icons-material/ArrowBack';
import EditIcon from '@mui/icons-material/Edit';
import { blogsApi, type BlogPostDetailDto } from '../api/client';
import { colors } from '../theme/colors';

function formatDate(value: string) {
  return new Date(value).toLocaleDateString('ru-RU', {
    day: 'numeric',
    month: 'long',
    year: 'numeric',
  });
}

export default function BlogPage() {
  const { id } = useParams();
  const navigate = useNavigate();
  const [post, setPost] = useState<BlogPostDetailDto | null>(null);
  const [loading, setLoading] = useState(true);
  const [editing, setEditing] = useState(false);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState('');
  const [title, setTitle] = useState('');
  const [text, setText] = useState('');
  const [isLocked, setIsLocked] = useState(false);

  useEffect(() => {
    if (!id) return;
    setLoading(true);
    setError('');
    blogsApi.get(id)
      .then(response => {
        setPost(response.data);
        setTitle(response.data.title);
        setText(response.data.text);
        setIsLocked(response.data.isLocked);
      })
      .catch(() => setError('Не удалось загрузить запись.'))
      .finally(() => setLoading(false));
  }, [id]);

  function startEditing() {
    if (!post) return;
    setTitle(post.title);
    setText(post.text);
    setIsLocked(post.isLocked);
    setEditing(true);
    setError('');
  }

  function cancelEditing() {
    if (!post) return;
    setTitle(post.title);
    setText(post.text);
    setIsLocked(post.isLocked);
    setEditing(false);
    setError('');
  }

  async function handleSave() {
    if (!id || !title.trim()) {
      setError('Заголовок обязателен.');
      return;
    }
    setSaving(true);
    setError('');
    try {
      const response = await blogsApi.update(id, {
        title: title.trim(),
        text,
        isLocked,
      });
      setPost(response.data);
      setEditing(false);
    } catch {
      setError('Не удалось сохранить запись.');
    } finally {
      setSaving(false);
    }
  }

  if (loading) {
    return (
      <Box sx={{ display: 'flex', justifyContent: 'center', pt: 4 }}>
        <CircularProgress />
      </Box>
    );
  }

  if (!post) {
    return (
      <Box sx={{ p: 2 }}>
        <Typography>{error || 'Запись не найдена.'}</Typography>
        <Button sx={{ mt: 2 }} onClick={() => navigate('/blogs')}>К списку блогов</Button>
      </Box>
    );
  }

  return (
    <Box sx={{
      minHeight: 'calc(100vh - 56px)',
      px: { xs: 2, md: 4 },
      py: 3,
      background: 'linear-gradient(135deg, #f8fbff 0%, #eef4fb 100%)',
    }}>
      <Box sx={{ maxWidth: 820, mx: 'auto' }}>
        <Stack direction="row" spacing={1} sx={{ mb: 2, alignItems: 'center' }}>
          <IconButton onClick={() => navigate('/blogs')}><ArrowBackIcon /></IconButton>
          <Typography sx={{ flex: 1, fontWeight: 700, color: '#64748b' }}>Блог</Typography>
          {editing ? (
            <>
              <Button onClick={cancelEditing} disabled={saving}>Отмена</Button>
              <Button variant="contained" onClick={handleSave} disabled={saving}>
                {saving ? 'Сохранение…' : 'Сохранить'}
              </Button>
            </>
          ) : (
            <Button startIcon={<EditIcon />} variant="outlined" onClick={startEditing}>
              Редактировать
            </Button>
          )}
        </Stack>
        {error && <Alert severity="error" sx={{ mb: 2 }}>{error}</Alert>}
        <Paper elevation={0} sx={{
          p: { xs: 3, md: 4 },
          borderRadius: 4,
          border: '1px solid rgba(148, 163, 184, 0.22)',
          background: '#fff',
          boxShadow: '0 18px 44px rgba(15, 23, 42, 0.08)',
        }}>
          {editing ? (
            <Stack spacing={2}>
              <TextField
                label="Заголовок"
                fullWidth
                value={title}
                onChange={event => setTitle(event.target.value)}
              />
              <TextField
                label="Текст (HTML)"
                fullWidth
                multiline
                minRows={16}
                value={text}
                onChange={event => setText(event.target.value)}
                slotProps={{ input: { sx: { fontFamily: 'monospace', fontSize: 14 } } }}
              />
              <FormControlLabel
                control={<Switch checked={isLocked} onChange={event => setIsLocked(event.target.checked)} />}
                label="Закрытая запись"
              />
            </Stack>
          ) : (
            <>
              <Stack direction="row" spacing={1} sx={{ mb: 2, alignItems: 'center' }}>
                <Chip
                  label={post.isLocked ? 'Закрыта' : 'Блог'}
                  size="small"
                  sx={{ bgcolor: '#e0f2fe', color: '#0369a1', fontWeight: 800 }}
                />
                <Typography variant="caption" sx={{ color: '#64748b', fontWeight: 700 }}>
                  {formatDate(post.publishedAt)}
                </Typography>
                {post.lastEditDate && (
                  <Typography variant="caption" sx={{ color: '#94a3b8' }}>
                    · изменено {formatDate(post.lastEditDate)}
                  </Typography>
                )}
              </Stack>
              <Typography component="h1" sx={{
                mb: 2,
                fontSize: { xs: 28, md: 36 },
                fontWeight: 820,
                letterSpacing: -1,
                color: '#0f172a',
              }}>
                {post.title}
              </Typography>
              <Stack direction="row" spacing={1.5} sx={{ mb: 3, alignItems: 'center' }}>
                <Box sx={{
                  width: 34,
                  height: 34,
                  borderRadius: '50%',
                  bgcolor: colors.tint,
                  color: '#fff',
                  display: 'flex',
                  alignItems: 'center',
                  justifyContent: 'center',
                  fontSize: 14,
                  fontWeight: 700,
                }}>
                  {post.author.charAt(0)}
                </Box>
                <Typography sx={{ color: '#475569', fontWeight: 700 }}>{post.author}</Typography>
              </Stack>
              <Box
                sx={{
                  color: '#334155',
                  lineHeight: 1.7,
                  '& img': { maxWidth: '100%', height: 'auto', borderRadius: 2 },
                  '& a': { color: colors.tint },
                  '& p': { mb: 1.5 },
                }}
                dangerouslySetInnerHTML={{ __html: post.text }}
              />
            </>
          )}
        </Paper>
      </Box>
    </Box>
  );
}
